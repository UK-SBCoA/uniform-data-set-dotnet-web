using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UDS.Net.API.Client;
using UDS.Net.Dto;
using UDS.Net.Services;
using UDS.Net.Services.DomainModels;
using UDS.Net.Services.Extensions;

namespace UDS.Net.Web.MVC.Services
{
    /// <summary>
    /// This service uses this API client and maps to domain model used in
    /// the component librar
    /// </summary>
    public class VisitService : IVisitService
    {
        private readonly IApiClient _apiClient;

        public VisitService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<Visit> Add(string username, Visit entity)
        {
            var dto = await _apiClient.VisitClient.Post(entity.ToDto());

            return dto.ToDomain(username);
        }

        public async Task<int> Count(string username)
        {
            return await _apiClient.VisitClient.Count();
        }

        public async Task<int> CountByStatus(string username, string[] statuses = null)
        {
            return await _apiClient.VisitClient.GetCountOfVisitsAtStatus(statuses);
        }

        public async Task<int> CountByDateRangeAndStatus(string username, string[] statuses, DateTime? startDate, DateTime? endDate)
        {
            return await _apiClient.VisitClient.GetCountOfVisitsAtDateRangeAndStatus(statuses, startDate, endDate);
        }

        public async Task<Visit> GetById(string username, int id)
        {
            var visitDto = await _apiClient.VisitClient.Get(id);

            if (visitDto != null)
            {
                return visitDto.ToDomain(username);
            }
            throw new Exception("Visit not found");
        }

        public async Task<Visit> GetByIdWithForm(string username, int id, string formId, bool? includeAge = false)
        {
            var visitDto = await _apiClient.VisitClient.GetWithForm(id, formId);

            if (visitDto != null)
            {
                if (includeAge.HasValue && includeAge == true)
                {
                    var participant = await _apiClient.ParticipationClient.Get(visitDto.ParticipationId);
                    if (participant != null)
                    {
                        //Only initial visits contain the BIRTHYR property
                        var initialVisit = participant.Visits
                        .Where(v => v.PACKET == "I" || v.PACKET == "I4" && v.FORMVER == "4")
                        .FirstOrDefault();

                        var initialVisitA1Fields = await _apiClient.VisitClient.GetWithForm(initialVisit.Id, "A1");

                        var a1Fields = (A1Dto)initialVisitA1Fields.Forms
                            .Where(f => f.Kind == "A1")
                            .FirstOrDefault();
                        if (a1Fields != null && a1Fields.BIRTHYR != null)
                        {
                            var ageAtVisit = visitDto.CreatedAt.Year - a1Fields.BIRTHYR;
                            return visitDto.ToDomain(username, ageAtVisit);
                        }
                    }
                }
                return visitDto.ToDomain(username); // converting to domain object implements business rules for shown forms
            }

            throw new Exception("Visit with form not found");
        }

        public async Task<Visit> GetByIdWithForms(string username, int id, string[] formKinds)
        {
            var visitDto = await _apiClient.VisitClient.GetWithForms(id, formKinds);
            if (visitDto != null)
            {
                return visitDto.ToDomain(username);
            }
            throw new Exception("Visit with forms not found");
        }

        public async Task<Visit> GetWithFormByParticipantAndVisitNumber(string username, int participationId, int visitNumber, string formKind)
        {
            var visitDto = await _apiClient.VisitClient.GetByVisitNumber(participationId, visitNumber, formKind);

            if (visitDto != null)
            {
                return visitDto.ToDomain(username);
            }

            return null;
        }

        public async Task<IEnumerable<Visit>> List(string username, int pageSize = 10, int pageIndex = 1)
        {
            var visitDtos = await _apiClient.VisitClient.Get(pageSize, pageIndex);

            if (visitDtos != null)
            {
                return visitDtos.Select(d => d.ToDomain(username)).ToList();
            }

            return new List<Visit>();
        }

        public async Task<IEnumerable<Visit>> ListByStatus(string username, int pageSize = 10, int pageIndex = 1, string[] filterItems = null)
        {
            if (filterItems != null)
            {
                var visitDtos = await _apiClient.VisitClient.GetVisitsAtStatus(filterItems, pageSize, pageIndex);

                if (visitDtos != null)
                {
                    return visitDtos.Select(d => d.ToDomain(username)).ToList();
                }
            }

            return new List<Visit>();
        }

        public async Task<List<Visit>> ListByDateRangeAndStatus(string username, string[] statuses, DateTime? startDate, DateTime? endDate, int pageSize = 10, int pageIndex = 1)
        {
            var visitDtos = await _apiClient.VisitClient.GetVisitsAtDateRangeAndStatus(statuses, startDate, endDate, pageSize, pageIndex);

            if (visitDtos != null)
            {
                return visitDtos.Select(d => d.ToDomain(username)).ToList();
            }

            return new List<Visit>();
        }

        public async Task<Visit> Patch(string username, Visit entity)
        {
            // TODO update visit
            return entity;
        }

        public async Task Remove(string username, Visit entity)
        {
        }

        private async Task<Visit> UpdateVisit(string username, VisitDto dto)
        {
            if (dto.IsDeleted)
            {
                dto.DeletedBy = username;
            }
            else
                dto.ModifiedBy = username;

            await _apiClient.VisitClient.Put(dto.Id, dto);

            var updatedDto = await _apiClient.VisitClient.Get(dto.Id);

            return updatedDto.ToDomain(username);
        }

        public async Task<Visit> Update(string username, Visit entity)
        {
            var dto = entity.ToDto();
            return await UpdateVisit(username, dto);
        }

        public async Task<Visit> UpdateForm(string username, Visit entity, string formId)
        {
            var dto = entity.ToDto(formId);
            return await UpdateVisit(username, dto);
        }

        public async Task<int> GetNextVisitNumber(string username, int participationId)
        {
            var participation = await _apiClient.ParticipationClient.Get(participationId);

            return participation.LastVisitNumber + 1;
        }

        public async Task<int> GetVisitCountByVersion(string username, int participationId, string version)
        {
            if (version.Contains("4"))
            {
                var participation = await _apiClient.ParticipationClient.Get(participationId);

                return participation.VisitCount;
            }
            else
                throw new NotImplementedException("The developer must update with functionality to support pre-UDS version 4.");
        }

        public async Task<string> GetNextFormKind(string username, int id, string currentFormKind)
        {
            var ordering = await GetFormOrder(username, id);

            string nextFormId = "";

            for (int i = 0; i < ordering.Count(); i++)
            {
                if (ordering[i] == currentFormKind)
                {
                    // check if there is a next form
                    if (i + 1 < ordering.Count())
                    {
                        nextFormId = ordering[i + 1];
                        break;
                    }
                }

            }

            return nextFormId;
        }

        public async Task<List<string>> GetFormOrder(string username, int id)
        {
            // In this implementation we are sorting by kind alphabetically, but other organizations may want the flexibilty to order forms by another parameter.
            var visit = await GetById(username, id);
            return visit.Forms.OrderBy(f => f.Kind).Select(f => f.Kind).ToList();
        }

        public async Task<Visit> PatchStatus(string username, Visit entity)
        {
            if (entity == null)
                return null;

            var dto = await _apiClient.VisitClient.Put(entity.Id, entity.ToDto());

            return dto.ToDomain(username);
        }

        public async Task<Visit> GetFormVariableValues(string username, int id, string formKind, string secondaryFormKind, string[] variableNames)
        {
            var visit = await GetByIdWithForms(username, id, new[] { formKind, secondaryFormKind });

            var secondaryForm = visit.Forms
                .FirstOrDefault(f => f.Kind == secondaryFormKind);

            if (secondaryForm?.Fields == null)
                return visit;

            var fields = secondaryForm.Fields;
            var fieldsType = fields.GetType();

            // Create a new instance of the same concrete fields type.
            var newFields = Activator.CreateInstance(fieldsType);

            if (newFields == null)
                return visit;

            foreach (var variableName in variableNames)
            {
                var property = fieldsType.GetProperty(variableName);

                if (property == null)
                    continue;

                var value = property.GetValue(fields);

                property.SetValue(newFields, value);
            }

            // Replace the original fields with the filtered fields.
            secondaryForm.Fields = (IFormFields)newFields;

            return visit;
        }
    }
}

