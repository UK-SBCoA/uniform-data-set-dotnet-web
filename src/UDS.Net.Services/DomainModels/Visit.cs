using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UDS.Net.Services.DomainModels.Forms;
using UDS.Net.Services.DomainModels.Submission;
using UDS.Net.Services.Enums;

namespace UDS.Net.Services.DomainModels
{
    /// <summary>
    /// Visit domain model and forms contracts
    /// </summary>
    public class Visit
    {
        private Dictionary<string, FormContract[]> _formsContract = new Dictionary<string, FormContract[]>();

        public int? AgeAtVisit { get; set; }

        public int Id { get; set; }

        public int ParticipationId { get; set; }

        public int VISITNUM { get; set; }

        public string FORMVER { get; set; } = "";

        public PacketKind PACKET { get; set; }

        public DateTime VISIT_DATE { get; set; }

        public string INITIALS { get; set; }

        public PacketStatus Status { get; private set; }

        public DateTime CreatedAt { get; set; }

        public string CreatedBy { get; set; }

        public string ModifiedBy { get; set; }

        public string DeletedBy { get; set; }

        public bool IsDeleted { get; set; }

        // Read more https://github.com/dotnet/aspnetcore/blob/6d30638626ff0f471f431ae2247ce95480e418ef/src/Mvc/Mvc.Abstractions/src/ModelBinding/ModelStateDictionary.cs#L616
        public bool IsValid
        {
            get
            {
                //return GetValidity("", 0);
                return TryValidate();
            }

        }

        /// <summary>
        /// This only checks if it could be finalized, not that it follows the rules for status changes
        /// </summary>
        public bool IsFinalizable
        {
            get
            {
                bool finalizable = false;

                // double check that it does not have unresolved errors
                if (this.UnresolvedErrorCount.HasValue && this.UnresolvedErrorCount.Value > 0)
                    return finalizable;

                // now check that all the forms follow the contract to be finalized
                if (this.Forms != null && this.Forms.Count() > 0 && _formsContract != null)
                {
                    var packetKindFormsContract = _formsContract.Where(u => u.Key == this.PACKET.ToString()).FirstOrDefault();
                    if (packetKindFormsContract.Value != null) // do we have a contract matching the packet kind?
                    {
                        foreach (var formContract in packetKindFormsContract.Value)
                        {
                            // if the form exists in the formscontract
                            if (this.Forms.Where(f => formContract.Abbreviation == f.Kind).Any())
                            {
                                var form = this.Forms.Where(f => formContract.Abbreviation == f.Kind).FirstOrDefault();

                                if (form.Status == FormStatus.Finalized)
                                    finalizable = true; // when a form in the contract is finalized then we will have a running finalizable = true, if we successfully make it through the list then it should remain true
                                else
                                {
                                    finalizable = false;
                                    break; // as soon as a form is found that is not finalized we can break out of the loop and immediately return false
                                }
                            }
                            else
                            {
                                // this shouldn't be reached, but just in case there is an error elsewhere we are returning false if the packet doesn't contain a form in the forms contract
                                finalizable = false;
                                break;
                            }
                        }
                    }
                }

                return finalizable;
            }
        }

        public Participation Participation { get; set; } = new Participation();

        public IList<Form> Forms { get; set; } = new List<Form>();

        private void BuildFormsContract(string version, PacketKind kind, DateTime visitDate, IList<Form> existingForms)
        {
            if (version == "4")
            {
                _formsContract = new Dictionary<string, FormContract[]>
                {
                    {
                        PacketKind.I.ToString(),
                        new FormContract[]
                        {
                            new FormContract("A1", true),
                            new FormContract("A1a", false),
                            new FormContract("A2", false),
                            new FormContract("A3", true),
                            new FormContract("A4", true),
                            new FormContract("A4a", true),
                            new FormContract("A5D2", true),
                            new FormContract("B1", false),
                            new FormContract("B3", false),
                            new FormContract("B4", true),
                            new FormContract("B5", false),
                            new FormContract("B6", false),
                            new FormContract("B7", false),
                            new FormContract("B8", true),
                            new FormContract("B9", true),
                            new FormContract("C2", true), // C2C2T
                            new FormContract("D1a", true),
                            new FormContract("D1b", true),
                            new FormContract("D1c", false)

                        }
                    },
                    {
                        PacketKind.I4.ToString(),
                        new FormContract[]
                        {
                            new FormContract("A1", true),
                            new FormContract("A1a", false),
                            new FormContract("A2", false),
                            new FormContract("A3", true),
                            new FormContract("A4", true),
                            new FormContract("A4a", true),
                            new FormContract("A5D2", true),
                            new FormContract("B1", false),
                            new FormContract("B3", false),
                            new FormContract("B4", true),
                            new FormContract("B5", false),
                            new FormContract("B6", false),
                            new FormContract("B7", false),
                            new FormContract("B8", true),
                            new FormContract("B9", true),
                            new FormContract("C2", true), // C2C2T
                            new FormContract("D1a", true),
                            new FormContract("D1b", true),
                            new FormContract("D1c", false)

                        }
                    },
                    {
                        PacketKind.F.ToString(), // TODO follow-up visit contracts haven't been published
                        new FormContract[]
                        {
                            new FormContract("A1", true),
                            new FormContract("A1a", false),
                            new FormContract("A2", false),
                            new FormContract("A3", true),
                            new FormContract("A4", true),
                            new FormContract("A4a", true),
                            new FormContract("A5D2", true),
                            new FormContract("B1", false),
                            new FormContract("B3", false),
                            new FormContract("B4", true),
                            new FormContract("B5", false),
                            new FormContract("B6", false),
                            new FormContract("B7", false),
                            new FormContract("B8", true),
                            new FormContract("B9", true),
                            new FormContract("C2", true), // C2C2T
                            new FormContract("D1a", true),
                            new FormContract("D1b", true),
                            new FormContract("D1c", false)
                        }
                    }
                };

                var formDefinitions = _formsContract.Where(u => u.Key == kind.ToString()).FirstOrDefault();

                foreach (var formContract in formDefinitions.Value)
                {
                    bool hasExisting = false;

                    if (existingForms != null && existingForms.Count() > 0)
                    {
                        hasExisting = existingForms.Where(f => f.Kind == formContract.Abbreviation).Any();
                    }

                    if (hasExisting)
                    {
                        var existing = existingForms.Where(f => f.Kind == formContract.Abbreviation).FirstOrDefault();

                        Forms.Add(new Form(Id, existing.Id, existing.Title, existing.Kind, formContract.IsRequiredForVisitKind, existing.Status, existing.FRMDATE, existing.INITIALS, existing.LANG, existing.MODE, existing.RMREAS, existing.RMMODE, existing.NOT, existing.ADMIN, existing.CreatedAt, existing.CreatedBy, existing.ModifiedBy, existing.DeletedBy, existing.IsDeleted, existing.Fields, existing.UnresolvedErrors));
                    }
                    else
                    {
                        Forms.Add(new Form(Id, formContract.Abbreviation, formContract.IsRequiredForVisitKind, visitDate, CreatedBy, kind));
                    }
                }


            }
        }

        private bool GetValidity(string node, int currentDepth)
        {
            // TODO check each property if it has been validated or if it's unvalidated
            // then if unvalidated, check if it is invalid
            return true;
        }

        public int? UnresolvedErrorCount { get; private set; }

        public IList<PacketSubmissionError> UnresolvedErrors { get; set; } = new List<PacketSubmissionError>();

        //public int Count { get; private set; }

        public bool TryUpdateStatus(PacketStatus status)
        {
            bool updatePossible = false;
            if (this.Status == PacketStatus.Pending)
            {
                if (status == PacketStatus.Pending)
                    updatePossible = true;
                else if (status == PacketStatus.Finalized)
                {
                    if (this.IsFinalizable)
                        updatePossible = true;
                }
            }
            else if (this.Status == PacketStatus.Finalized)
            {
                if (status == PacketStatus.Pending)
                    updatePossible = true; // revert
                else if (status == PacketStatus.Submitted)
                    updatePossible = true;
            }
            else if (this.Status == PacketStatus.FailedErrorChecks)
            {
                if (status == PacketStatus.Pending)
                    updatePossible = true;
            }
            else if (this.Status == PacketStatus.PassedErrorChecks)
            {
                if (status == PacketStatus.Pending)
                    updatePossible = true;
                else if (status == PacketStatus.Frozen)
                    updatePossible = true;
            }
            else if (this.Status == PacketStatus.Frozen)
            {
                if (status == PacketStatus.Pending)
                    updatePossible = true;
            }
            else if (this.Status == PacketStatus.Submitted)
            {
                // Submitted forms can change to failed error checks when an error count is submitted
                if (status == PacketStatus.FailedErrorChecks)
                    updatePossible = true;

                // Forms checked as success change to Passed error checks with an error count of 0
                if (status == PacketStatus.PassedErrorChecks)
                    updatePossible = true;
            }
            return updatePossible;
        }

        public bool UpdateStatus(PacketStatus status)
        {
            if (TryUpdateStatus(status))
            {
                this.Status = status;
                return true;
            }
            return false;
        }

        public Visit(int id, int number, int participationId, string version, PacketKind packet, DateTime visitDate, string initials, PacketStatus status, DateTime createdAt, string createdBy, string modifiedBy, string deletedBy, bool isDeleted, IList<Form> existingForms)
        {
            Id = id;
            VISITNUM = number;
            ParticipationId = participationId;
            FORMVER = version;
            PACKET = packet;
            VISIT_DATE = visitDate;
            INITIALS = initials;
            Status = status;
            CreatedAt = createdAt;
            CreatedBy = createdBy;
            ModifiedBy = modifiedBy;
            DeletedBy = deletedBy;
            IsDeleted = IsDeleted;

            if (existingForms == null)
                existingForms = new List<Form>();

            BuildFormsContract(FORMVER, PACKET, VISIT_DATE, existingForms);
        }

        public Visit(int id, int? age, int number, int participationId, string version, PacketKind packet, DateTime visitDate, string initials, PacketStatus status, DateTime createdAt, string createdBy, string modifiedBy, string deletedBy, bool isDeleted, IList<Form> existingForms, int? unresolvedErrorCount, IList<PacketSubmissionError> unresolvedErrors)
        {
            Id = id;
            AgeAtVisit = age;
            VISITNUM = number;
            ParticipationId = participationId;
            FORMVER = version;
            PACKET = packet;
            VISIT_DATE = visitDate;
            INITIALS = initials;
            Status = status;
            CreatedAt = createdAt;
            CreatedBy = createdBy;
            ModifiedBy = modifiedBy;
            DeletedBy = deletedBy;
            IsDeleted = IsDeleted;
            UnresolvedErrorCount = unresolvedErrorCount;

            if (existingForms == null)
                existingForms = new List<Form>();

            BuildFormsContract(FORMVER, PACKET, VISIT_DATE, existingForms);

            if (unresolvedErrors != null)
                UnresolvedErrors = unresolvedErrors;
        }

        public Visit(int id, int? age, int number, int participationId, Participation participation, string version, PacketKind packet, DateTime visitDate, string initials, PacketStatus status, DateTime createdAt, string createdBy, string modifiedBy, string deletedBy, bool isDeleted, IList<Form> existingForms, int? unresolvedErrorCount, IList<PacketSubmissionError> unresolvedErrors)
            : this(id, age, number, participationId, version, packet, visitDate, initials, status, createdAt, createdBy, modifiedBy, deletedBy, isDeleted, existingForms, unresolvedErrorCount, unresolvedErrors)
        {
            if (participation != null)
            {
                Participation = participation;
            }
        }

        // TODO There's form fields and then there's validation rules for the form fields based on visit type
        // look up generics builder
        // https://stackoverflow.com/questions/30895888/setting-common-base-class-properties-when-creating-objects
        // TODO Use notifications pattern to return errors and not throwing exceptions

        public bool TryValidate(D1aFormFields previousD1a = null)
        {
            // TODO validate the visit against any rules that might have changed due to form fields changing
            var errors = GetModelErrors(previousD1a);
            if (errors != null && errors.Count() > 0)
                return false;
            else
                return true;
        }

        public IEnumerable<VisitValidationResult> GetModelErrors() => GetModelErrors(null);

        public IEnumerable<VisitValidationResult> GetModelErrors(D1aFormFields previousD1a)
        {
            List<VisitValidationResult> results = new List<VisitValidationResult>();

            A1FormFields a1 = GetFields<A1FormFields>("A1");
            A2FormFields a2 = GetFields<A2FormFields>("A2");
            A5D2FormFields a5d2 = GetFields<A5D2FormFields>("A5D2");
            B5FormFields b5 = GetFields<B5FormFields>("B5");

            if (a1 != null && a2 != null)
            {
                var livSitua = a1.LIVSITUA;
                var inLivWth = a2.INLIVWTH;

                if (inLivWth == 1 && livSitua == 1)
                {
                    results.Add(new VisitValidationResult(
                        "IF A2 Q3. INLIVWTH (lives with participant?)=1 (yes) then Form A1, Q12. LIVSITUA (participant's living situation) should not equal 1 (lives alone)",
                        new[] { "INLIVWTH", "LIVSITUA" }));
                }
            }

            if ((PACKET == PacketKind.I || PACKET == PacketKind.I4) && a1 != null && a5d2 != null && b5 != null)
            {
                var birthSex = a1.BIRTHSEX;
                var menarche = a5d2.MENARCHE;

                if (birthSex == 1 && menarche != null)
                {
                    results.Add(new VisitValidationResult(
                        "A1 sex cannot be male and A5D2 menstruation details be provided.",
                        new[] { "BIRTHSEX", "MENARCHE" }));
                }
            }

            if (previousD1a != null)
            {
                var current = GetFields<D1aFormFields>("D1a");

                if (current != null)
                {
                    void Check(string fieldName, bool? previous, bool? currentValue)
                    {
                        if (previous == true && currentValue != true)
                        {
                            results.Add(new VisitValidationResult(
                                $"D1a: {fieldName} was present in previous visit and must remain present in current visit.",
                                new[] { fieldName }
                            ));
                        }
                    }

                    Check("BIPOLDX", previousD1a.BIPOLDX, current.BIPOLDX);
                    Check("SCHIZOP", previousD1a.SCHIZOP, current.SCHIZOP);
                    Check("ANXIET", previousD1a.ANXIET, current.ANXIET);
                    Check("PTSDDX", previousD1a.PTSDDX, current.PTSDDX);
                    Check("OTHPSY", previousD1a.OTHPSY, current.OTHPSY);
                    Check("EPILEP", previousD1a.EPILEP, current.EPILEP);
                    Check("HYCEPH", previousD1a.HYCEPH, current.HYCEPH);
                    Check("HIV", previousD1a.HIV, current.HIV);
                }
            }

            return results;
        }

        public async Task<IEnumerable<VisitValidationResult>> GetModelAlerts(ILookupService lookupService)
        {
            List<VisitValidationResult> results = new List<VisitValidationResult>();

            A1FormFields a1 = GetFields<A1FormFields>("A1");
            A2FormFields a2 = GetFields<A2FormFields>("A2");
            A4GFormFields a4 = GetFields<A4GFormFields>("A4");
            A5D2FormFields a5d2 = GetFields<A5D2FormFields>("A5D2");
            B5FormFields b5 = GetFields<B5FormFields>("B5");
            B9FormFields b9 = GetFields<B9FormFields>("B9");
            D1aFormFields d1a = GetFields<D1aFormFields>("D1a");

            if (a1 != null && a2 != null && a5d2 != null && b5 != null && b9 != null && d1a != null)
            {
                var inRelTo = a2.INRELTO;
                var inLivWth = a2.INLIVWTH;
                var anx = b5.ANX;
                var anxiety = a5d2.ANXIETY;
                var beAnx = b9.BEANX;
                var anxiet = d1a.ANXIET;
                var normCog = d1a.NORMCOG;
                var decclin = b9.DECCLIN;
                var decclog = b9.DECCLCOG;
                var decClBe = b9.DECCLBE;

                if (inRelTo == 1 && inLivWth == 0)
                {
                    results.Add(new VisitValidationResult(
                        "A2 if q1. INRELTO = 1 (spouse, partner, or companion), then A2 q3. INLIVWTH should not equal 0 (does not live with co-participant).",
                        new[] { "INRELTO", "INLIVWTH" }));
                }

                if (anx.HasValue)
                {
                    if (anx == 0)
                    {
                        if (anxiety.HasValue && anxiety != 0)
                        {
                            results.Add(new VisitValidationResult(
                                "B5 if q6a. anx (anxiety) = 0 (no), then form A5D2, q6d. anxiety (anxiety disorder) should not equal 1 (active).",
                                new[] { "ANX", "ANXIETY" }));
                        }
                    }
                    else if (anx == 1)
                    {
                        if (anxiety.HasValue && anxiety != 1)
                        {
                            results.Add(new VisitValidationResult(
                                "B5 if q6a. anx (anxiety) = 1 (yes), then form A5D2, q6d. anxiety (anxiety disorder) should equal 1 (recent/active).",
                                new[] { "ANX", "ANXIETY" }));
                        }
                        if (beAnx.HasValue && beAnx != 1)
                        {
                            results.Add(new VisitValidationResult(
                                "B5 if q6a. anx (anxiety) = 1 (yes), then form B9, q12c. beanx (anxiety) should equal 1 (yes).",
                                new[] { "ANX", "BEANX" }));
                        }
                        if (anxiet.HasValue && anxiet != true)
                        {
                            results.Add(new VisitValidationResult(
                                "B5 if q6a. anx (anxiety) = 1 (yes), then form D1a, q14. anxiet (anxiety disorder (present)) should equal 1 (present).",
                                new[] { "ANX", "ANXIET" }));
                        }
                    }
                }

                if (normCog.HasValue && normCog == 0)
                {
                    if (!decclin.HasValue || decclin != 1)
                    {
                        results.Add(new VisitValidationResult(
                            "D1a if q2. NORMCOG = 0 (no), then B9 q7. DECCLIN (clinician observed decline) should equal 1 (yes).",
                            new[] { "NORMCOG", "DECCLIN" }));
                    }

                    bool hasCogDecline = decclog.HasValue && decclog == 1;
                    bool hasBehaviorDecline = decClBe.HasValue && decClBe == 1;

                    if (!hasCogDecline && !hasBehaviorDecline)
                    {
                        results.Add(new VisitValidationResult(
                            "D1a if q2. NORMCOG = 0 (no), then either B9 q8. DECCLCOG (cognitive decline) or q11. DECCLBE (behavioral decline) should equal 1 (yes).",
                            new[] { "NORMCOG", "DECCLCOG", "DECCLBE" }));
                    }
                }
            }

            if (a4 != null)
            {
                if (a4.A4Ds != null && a4.A4Ds.Any())
                {
                    var rxNormIds = a4.A4Ds
                        .Where(a => a != null && a.RxNormId != null)
                        .Select(a => a.RxNormId)
                        .ToList();

                    foreach (var id in rxNormIds)
                    {
                        var validRxCode = await lookupService.RxNormIsActive(id);

                        if (validRxCode != true)
                        {
                            var rxNormStatus = await lookupService.GetRxNormStatus(id);

                            results.Add(new VisitValidationResult(
                                $"A4 RxNormId '{id}' is not a valid drug code. The RxNorm status is listed as \"{rxNormStatus}\"",
                                new[] { "RxNormId" }
                            ));
                        }
                    }
                }
            }
            return results;
        }

        private T GetFields<T>(string kind)
        {
            return Forms
                .Where(f => f.Kind == kind)
                .Select(f => f.Fields)
                .OfType<T>()
                .FirstOrDefault();
        }
    }
}

