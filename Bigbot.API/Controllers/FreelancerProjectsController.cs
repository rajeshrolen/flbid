using Bigbot.Core.DBModels;
using System.Net.NetworkInformation;
using Bigbot.Core.Interface;
using Bigbot.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.API.Controllers
{
    [Route("api/freelancer")]
    [ApiController]
    public class FreelancerProjectsController : ControllerBase
    {
        private readonly IFreelancerProjectService _projectService;
        private readonly IBidService _bidService;
        private readonly IFreelancerBidService _freelancerBidService;
        private readonly IBidDraftRepository _bidDraftRepo;

        public FreelancerProjectsController(
      IFreelancerProjectService projectService,
      IBidService bidService,
       IFreelancerBidService freelancerBidService,
      IBidDraftRepository bidDraftRepo)
        {
            _projectService = projectService;
            _bidService = bidService;
            _freelancerBidService = freelancerBidService;
            _bidDraftRepo = bidDraftRepo;
        }


        [HttpGet("search")]
        public async Task<ActionResult<IReadOnlyList<FreelancerProjectDto>>> Search(
        [FromQuery] string appUserId,
        [FromQuery] string keyword = "",
        [FromQuery] int limit = 20,
        CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(appUserId))
                return BadRequest("appUserId is required.");

            if (limit <= 0) limit = 20;
            if (limit > 200) limit = 200;

            var projects = await _projectService.SearchActiveProjectsAsync(appUserId, keyword ?? "", limit, ct);
            return Ok(projects);
        }



        [HttpPost("{projectId:long}/generate-draft")]
        public async Task<ActionResult<object>> GenerateDraft(
       [FromRoute] long projectId,
       [FromQuery] string appUserId,
       [FromBody] FreelancerProjectDto project,
       CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(appUserId))
                return BadRequest("appUserId is required.");

            // Ensure request route projectId matches payload
            project.ProjectId = projectId;

            // Only one draft per project (enforced by UNIQUE UX_BidDrafts_ProjectId)
            var existing = await _bidDraftRepo.GetByProjectIdAsync(projectId, ct);

            // Generate AI bid
            var ai = await _bidService.GenerateBidAsync(project, ct);

            if (existing == null)
            {
                var draft = new Biddraft
                {
                    ProjectId = projectId,
                    ProposalText = ai.ProposalText,
                    Amount = ai.Amount,
                    PeriodDays = ai.PeriodDays,
                    MilestonePercentage = 100,
                    Status = 0, // 0=Draft
                    CreatedAtUtc = DateTime.UtcNow
                };

                var created = await _bidDraftRepo.CreateAndSaveAsync(draft, ct);

                return Ok(new
                {
                    draftId = created.Id,
                    projectId,
                    status = created.Status,
                    ai.ProposalText,
                    ai.Amount,
                    ai.PeriodDays,
                    MilestonePercentage = 100
                });
            }
            else
            {
                // overwrite draft
                existing.ProposalText = ai.ProposalText;
                existing.Amount = ai.Amount;
                existing.PeriodDays = ai.PeriodDays;
                existing.MilestonePercentage = 100;
                existing.Status = 0; // Draft
                existing.LastError = null;
                existing.FreelancerBidId = null;

                await _bidDraftRepo.UpdateAndSaveAsync(existing, ct);

                return Ok(new
                {
                    draftId = existing.Id,
                    projectId,
                    status = existing.Status,
                    ai.ProposalText,
                    ai.Amount,
                    ai.PeriodDays,
                    MilestonePercentage = 100
                });
            }
        }


        [HttpPost("{projectId:long}/place-bid")]
        public async Task<ActionResult<object>> PlaceBid(
        [FromRoute] long projectId,
        [FromQuery] string appUserId,
        CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(appUserId))
                return BadRequest("appUserId is required.");

            var draft = await _bidDraftRepo.GetByProjectIdAsync(projectId, ct);
            if (draft == null)
                return NotFound("Draft not found for this project. Generate draft first.");

            // If already sent, prevent duplicate bid
            if (draft.Status == 1 && draft.FreelancerBidId.HasValue)
                return Conflict("Bid already placed for this project. Hard delete draft to bid again.");

            try
            {
                // Place bid on Freelancer
                var (bidId, rawResponse) = await _freelancerBidService.PlaceBidAsync(
                    appUserId,
                    projectId,
                    draft.ProposalText,
                    draft.Amount,
                    draft.PeriodDays,
                    draft.MilestonePercentage,
                    ct);

                draft.Status = 1; // 1=Sent
                draft.FreelancerBidId = bidId;
                draft.LastError = null;

                await _bidDraftRepo.UpdateAndSaveAsync(draft, ct);

                return Ok(new
                {
                    projectId,
                    freelancerBidId = bidId,
                    response = rawResponse
                });
            }
            catch (Exception ex)
            {
                draft.Status = 2; // 2=Failed
                draft.LastError = ex.Message;

                await _bidDraftRepo.UpdateAndSaveAsync(draft, ct);

                return StatusCode(500, new
                {
                    message = "Failed to place bid.",
                    error = ex.Message
                });
            }
        }


        [HttpDelete("{projectId:long}/draft")]
        public async Task<ActionResult> HardDeleteDraft(
        [FromRoute] long projectId,
        CancellationToken ct = default)
        {
            await _bidDraftRepo.DeleteByProjectIdAsync(projectId, ct);
            return NoContent();
        }

        [HttpPost("run-once")]
        public async Task<ActionResult> RunOnce(CancellationToken ct)
        {
            await _freelancerBidService.RunOnceAsync(ct);
            return Ok(new { message = "RunOnce executed." });
        }


        [HttpPost("sync")]
        public async Task<ActionResult<object>> SyncNow(
        [FromBody] ProjectSyncBySkillsRequest req,
        [FromServices] IFreelancerProjectSyncService sync,
        CancellationToken ct)
        {
            if (req == null) return BadRequest("Body is required.");
            if (string.IsNullOrWhiteSpace(req.AppUserId)) return BadRequest("AppUserId is required.");
            if (req.UserId <= 0) return BadRequest("UserId is required.");
            if (req.SkillIds == null || req.SkillIds.Count == 0) return BadRequest("Select at least one skill.");

            var count = await sync.SyncNowAsync(req.AppUserId, req.UserId, req.SkillIds, req.Limit, ct);
            return Ok(new { insertedOrUpdated = count });
        }

    }
}
