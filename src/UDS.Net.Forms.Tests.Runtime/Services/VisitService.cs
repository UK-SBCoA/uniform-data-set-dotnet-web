using Microsoft.EntityFrameworkCore;
using UDS.Net.Forms.Tests.Runtime.Data;
using UDS.Net.Forms.Tests.Runtime.Extensions;
using UDS.Net.Services;
using UDS.Net.Services.DomainModels;
using UDS.Net.Services.Enums;

namespace UDS.Net.Forms.Tests.Runtime.Services
{
    // As tests are added, add more functionality in two methods here:
    //     1. GetByIdWithForm
    //     2. UpdateForm
    // Also will need to add conversions in EntityToDomainMapper and DomainToEntityMapper
    public class VisitService : IVisitService
    {
        private readonly TestDbContext _context;

        public VisitService(TestDbContext context)
        {
            _context = context;
        }

        public async Task<Visit> Add(string username, Visit entity)
        {
            var packet = new API.Entities.Packet
            {
                ParticipationId = entity.ParticipationId,
                VISITNUM = entity.VISITNUM,
                FORMVER = entity.FORMVER,
                PACKET = entity.PACKET.ToString(),
                VISIT_DATE = entity.VISIT_DATE,
                INITIALS = entity.INITIALS,
                Status = API.Entities.PacketStatus.Pending,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy
            };

            _context.Packets.Add(packet);
            await _context.SaveChangesAsync();
            entity.Id = packet.Id;

            var count = await _context.Packets.CountAsync();

            return entity;
        }

        public async Task<int> Count(string username)
        {
            return await _context.Packets.CountAsync();
        }

        public async Task<Visit> GetById(string username, int id)
        {
            var count = await _context.Packets.CountAsync();
            var packet = await _context.Packets.FindAsync(id);

            if (packet == null)
            {
                return null;
            }

            //DEVNOTE: visit constructor used needs an enum.packetKind, creating a variable to use for constuctor temporarily
            var packetKind = PacketKind.I;

            if (packet.PACKET.ToString() == "F")
            {
                packetKind = PacketKind.F;
            }

            return new Visit(packet.Id, packet.VISITNUM, packet.ParticipationId, packet.FORMVER, packetKind, packet.VISIT_DATE, packet.INITIALS, PacketStatus.Pending, packet.CreatedAt, packet.CreatedBy, packet.ModifiedBy, packet.DeletedBy, packet.IsDeleted, new List<Form>());
        }
        public async Task<Visit> GetByIdWithForms(string username, int id, string[] formKinds)
        {
            throw new NotImplementedException();
        }

        public Task<Visit> GetByIdWithSubmissions(string username, int id, int pageSize = 10, int pageIndex = 1)
        {
            throw new NotImplementedException();
        }

        public async Task<Visit> GetByIdWithForm(string username, int id, string formId, bool? includeAge = false)
        {
            int? ageAtVisit = null;
            if (!String.IsNullOrWhiteSpace(formId))
            {
                // TODO Include related forms as tests are added
                var packet = await _context.Packets
                    .Include(v => v.A1)
                    .Include(v => v.A3)
                    .Include(v => v.A4)
                    .Include(v => v.A4a)
                    .Include(v => v.A5D2)
                    .Include(v => v.B9)
                    .Include(v => v.C2)
                    .Include(v => v.D1a)
                    .Where(v => v.Id == id)
                    .FirstOrDefaultAsync();

                if (packet != null)
                {
                    var packetKind = PacketKind.I;

                    if (packet.PACKET.ToString() == "F")
                    {
                        packetKind = PacketKind.F;
                    }
                    List<Form> forms = new List<Form>();

                    // TODO add more forms here as tests are added
                    if (packet.A1 != null)
                    {
                        var a1 = packet.A1.Convert(packet.Id, username, packetKind);
                        forms.Add(a1);
                    }

                    if (packet.A3 != null)
                    {
                        var a3 = packet.A3.Convert(packet.Id, username, packetKind);
                        forms.Add(a3);
                    }
                    if (packet.A4 != null)
                    {
                        var a4 = packet.A4.Convert(packet.Id, username, packetKind);
                        forms.Add(a4);
                    }
                    if (packet.A4a != null)
                    {
                        var a4a = packet.A4a.Convert(packet.Id, username, packetKind);
                        forms.Add(a4a);
                    }
                    if (packet.A5D2 != null)
                    {
                        var a5d2 = packet.A5D2.Convert(packet.Id, username, packetKind);
                        forms.Add(a5d2);
                    }
                    if (packet.B9 != null)
                    {
                        var B9 = packet.B9.Convert(packet.Id, username, packetKind);
                        forms.Add(B9);
                    }
                    if (packet.C2 != null)
                    {
                        // get the dto then convert to domain with UDS.Net.Services.Extensions
                        var c2 = packet.C2.Convert(packet.Id, username, packetKind);
                        forms.Add(c2);
                    }
                    if (packet.D1a != null)
                    {
                        var d1a = packet.D1a.Convert(packet.Id, username, packetKind);
                        forms.Add(d1a);
                    }


                    if (includeAge.HasValue && includeAge == true)
                    {
                        var a1 = _context.A1s
                            .Where(v => v.Id == id)
                            .FirstOrDefault();
                        if (a1 != null)
                        {
                            ageAtVisit = packet.CreatedAt.Year - a1.BIRTHYR;
                        }
                    }
                    //DEVNOTE: visit constructor used needs an enum.packetKind, creating a variable to use for constuctor temporarily
                    var visit = new Visit(packet.Id, packet.VISITNUM, packet.ParticipationId, packet.FORMVER, packetKind, packet.VISIT_DATE, packet.INITIALS, PacketStatus.Pending, packet.CreatedAt, packet.CreatedBy, packet.ModifiedBy, packet.DeletedBy, packet.IsDeleted, forms);
                    visit.AgeAtVisit = ageAtVisit;
                    return visit;
                }
            }

            return null;
        }

        public async Task<List<string>> GetFormOrder(string username, int visitId)
        {
            var packet = await GetById(username, visitId);
            return packet.Forms.OrderBy(f => f.Kind).Select(f => f.Kind).ToList();
        }

        public async Task<string> GetNextFormKind(string username, int visitId, string currentFormKind)
        {
            return "B1";
        }

        public async Task<int> GetNextVisitNumber(string username, int participationId)
        {
            var mostRecent = await _context.Packets
                .Where(p => p.ParticipationId == participationId)
                .OrderByDescending(p => p.VISITNUM)
                .FirstOrDefaultAsync();

            if (mostRecent != null)
                return mostRecent.VISITNUM + 1;
            else
                return 1;

        }

        public async Task<int> GetVisitCountByVersion(string username, int participationId, string version)
        {
            //DEVNOTE: Manually entering FORMVER 4 here, the MVC pagemodel calls this method with version 4.0.0
            var packetsOfVersion = await _context.Packets
                    .Where(p => p.ParticipationId == participationId && p.FORMVER == "4")
                    .ToListAsync();

            return packetsOfVersion.Count;
        }

        public async Task<IEnumerable<Visit>> List(string username, int pageSize = 10, int pageIndex = 1)
        {
            return new List<Visit>();
        }

        public async Task<IEnumerable<Visit>> ListByStatus(string username, int pageSize = 10, int pageIndex = 1, string[] statuses = null)
        {
            return new List<Visit>();
        }

        public async Task<int> CountByStatus(string username, string[] statuses = null)
        {
            return 1;
        }

        public Task<List<Visit>> ListByDateRangeAndStatus(string username, string[] statuses, DateTime? startDate, DateTime? endDate, int pageSize = 10, int pageIndex = 1)
        {
            throw new NotImplementedException();
        }

        public Task<int> CountByDateRangeAndStatus(string username, string[] statuses, DateTime? startDate, DateTime? endDate)
        {
            throw new NotImplementedException();
        }



        public Task<Visit> Patch(string username, Visit entity)
        {
            throw new NotImplementedException();
        }

        public Task<Visit> PatchStatus(string username, Visit entity)
        {
            throw new NotImplementedException();
        }

        public Task<Visit> Update(string username, Visit entity)
        {
            throw new NotImplementedException();
        }

        public async Task<Visit> UpdateForm(string username, Visit entity, string formId)
        {
            if (String.IsNullOrWhiteSpace(formId))
                return null;

            // TODO Include related forms as tests are added
            var packet = await _context.Packets
                .Include(p => p.A1)
                .Include(p => p.A3)
                .Include(p => p.A4)
                .Include(p => p.A4a)
                .Include(p => p.A5D2)
                .Include(p => p.B9)
                .Include(p => p.C2)
                .Include(p => p.D1a)
                .Where(p => p.Id == entity.Id)
                .FirstOrDefaultAsync();

            var form = entity.Forms.Where(f => f.Kind == formId).FirstOrDefault();

            // TODO Add more as tests are added
            if (formId == "A1")
            {
                if (packet.A1 == null)
                {
                    packet.A1 = new API.Entities.A1
                    {
                        PacketId = packet.Id,
                        CreatedAt = packet.CreatedAt,
                        CreatedBy = packet.CreatedBy,
                        ModifiedBy = packet.ModifiedBy
                    };
                }
                var a1 = packet.A1;

                a1.UpdateFromDomain(formId, entity);

                await _context.SaveChangesAsync();

            }

            if (formId == "A3")
            {
                if (packet.A3 == null)
                {
                    packet.A3 = new API.Entities.A3
                    {
                        PacketId = packet.Id,
                        CreatedAt = packet.CreatedAt,
                        CreatedBy = packet.CreatedBy,
                        ModifiedBy = packet.ModifiedBy
                    };
                }
                if (packet.A3.SIB1 == null)
                    packet.A3.SIB1 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB2 == null)
                    packet.A3.SIB2 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB3 == null)
                    packet.A3.SIB3 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB4 == null)
                    packet.A3.SIB4 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB5 == null)
                    packet.A3.SIB5 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB6 == null)
                    packet.A3.SIB6 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB7 == null)
                    packet.A3.SIB7 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB8 == null)
                    packet.A3.SIB8 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB9 == null)
                    packet.A3.SIB9 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB10 == null)
                    packet.A3.SIB10 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB11 == null)
                    packet.A3.SIB11 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB12 == null)
                    packet.A3.SIB12 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB13 == null)
                    packet.A3.SIB13 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB14 == null)
                    packet.A3.SIB14 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB15 == null)
                    packet.A3.SIB15 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB16 == null)
                    packet.A3.SIB16 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB17 == null)
                    packet.A3.SIB17 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB18 == null)
                    packet.A3.SIB18 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB19 == null)
                    packet.A3.SIB19 = new API.Entities.A3FamilyMember();
                if (packet.A3.SIB20 == null)
                    packet.A3.SIB20 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID1 == null)
                    packet.A3.KID1 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID2 == null)
                    packet.A3.KID2 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID3 == null)
                    packet.A3.KID3 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID4 == null)
                    packet.A3.KID4 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID5 == null)
                    packet.A3.KID5 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID6 == null)
                    packet.A3.KID6 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID7 == null)
                    packet.A3.KID7 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID8 == null)
                    packet.A3.KID8 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID9 == null)
                    packet.A3.KID9 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID10 == null)
                    packet.A3.KID10 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID11 == null)
                    packet.A3.KID11 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID12 == null)
                    packet.A3.KID12 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID13 == null)
                    packet.A3.KID13 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID14 == null)
                    packet.A3.KID14 = new API.Entities.A3FamilyMember();
                if (packet.A3.KID15 == null)
                    packet.A3.KID15 = new API.Entities.A3FamilyMember();

                var a3 = packet.A3;

                a3.UpdateFromDomain(formId, entity);

                await _context.SaveChangesAsync();
            }

            if (formId == "A4")
            {
                if (packet.A4 == null)
                {
                    packet.A4 = new API.Entities.A4
                    {
                        PacketId = packet.Id,
                        CreatedAt = packet.CreatedAt,
                        CreatedBy = packet.CreatedBy,
                        ModifiedBy = packet.ModifiedBy
                    };
                }

                var a4 = packet.A4;

                a4.UpdateFromDomain(formId, entity);

                await _context.SaveChangesAsync();
            }

            if (formId == "A4a")
            {
                if (packet.A4a == null)
                {
                    packet.A4a = new API.Entities.A4a
                    {
                        PacketId = packet.Id,
                        CreatedAt = packet.CreatedAt,
                        CreatedBy = packet.CreatedBy,
                        ModifiedBy = packet.ModifiedBy
                    };
                    if (packet.A4a.Treatment1 == null)
                        packet.A4a.Treatment1 = new API.Entities.A4aTreatment();
                    if (packet.A4a.Treatment2 == null)
                        packet.A4a.Treatment2 = new API.Entities.A4aTreatment();
                    if (packet.A4a.Treatment3 == null)
                        packet.A4a.Treatment3 = new API.Entities.A4aTreatment();
                    if (packet.A4a.Treatment4 == null)
                        packet.A4a.Treatment4 = new API.Entities.A4aTreatment();
                    if (packet.A4a.Treatment5 == null)
                        packet.A4a.Treatment5 = new API.Entities.A4aTreatment();
                    if (packet.A4a.Treatment6 == null)
                        packet.A4a.Treatment6 = new API.Entities.A4aTreatment();
                    if (packet.A4a.Treatment7 == null)
                        packet.A4a.Treatment7 = new API.Entities.A4aTreatment();
                    if (packet.A4a.Treatment8 == null)
                        packet.A4a.Treatment8 = new API.Entities.A4aTreatment();
                }
                var a4a = packet.A4a;

                a4a.UpdateFromDomain(formId, entity);

                await _context.SaveChangesAsync();
            }

            if (formId == "A5D2")
            {
                if (packet.A5D2 == null)
                {
                    packet.A5D2 = new API.Entities.A5D2
                    {
                        PacketId = packet.Id,
                        CreatedAt = packet.CreatedAt,
                        CreatedBy = packet.CreatedBy,
                        ModifiedBy = packet.ModifiedBy
                    };
                }
                var a5d2 = packet.A5D2;

                a5d2.UpdateFromDomain(formId, entity);

                await _context.SaveChangesAsync();
            }
            if (formId == "B9")
            {
                if (packet.B9 == null)
                {
                    packet.B9 = new API.Entities.B9
                    {
                        PacketId = packet.Id,
                        CreatedAt = packet.CreatedAt,
                        CreatedBy = packet.CreatedBy,
                        ModifiedBy = packet.ModifiedBy
                    };
                }
                var B9 = packet.B9;

                B9.UpdateFromDomain(formId, entity);

                await _context.SaveChangesAsync();
            }
            if (formId == "C2")
            {
                if (packet.C2 == null)
                {
                    // TODO if this is a new C2, then C2 in the db == null, so we need to instantiate it
                    packet.C2 = new API.Entities.C2
                    {
                        PacketId = packet.Id,
                        CreatedAt = packet.CreatedAt,
                        CreatedBy = packet.CreatedBy,
                        ModifiedBy = packet.ModifiedBy
                    };
                }
                var c2 = packet.C2;

                c2.UpdateFromDomain(formId, entity);

                await _context.SaveChangesAsync();
            }

            if (formId == "D1a")
            {
                if (packet.D1a == null)
                {
                    packet.D1a = new API.Entities.D1a
                    {
                        PacketId = packet.Id,
                        CreatedAt = packet.CreatedAt,
                        CreatedBy = packet.CreatedBy,
                        ModifiedBy = packet.ModifiedBy
                    };
                }
                var d1a = packet.D1a;

                d1a.UpdateFromDomain(formId, entity);

                await _context.SaveChangesAsync();
            }

            return entity;
        }

        public Task Remove(string username, Visit entity)
        {
            throw new NotImplementedException();
        }

        public async Task<Visit>? GetWithFormByParticipantAndVisitNumber(string username, int participationId, int visitNumber, string formKind)
        {
            var packet = await _context.Packets
                .Include(v => v.A1)
                .Include(v => v.A3)
                .Include(v => v.A4)
                .Include(v => v.A4a)
                .Include(v => v.A5D2)
                .Include(v => v.B9)
                .Include(v => v.D1a)
                .Where(v => v.ParticipationId == participationId && v.VISITNUM == visitNumber)
                .FirstOrDefaultAsync();

            if (packet == null) return null;

            var packetKind = PacketKind.I;

            if (packet.PACKET.ToString() == "F")
            {
                packetKind = PacketKind.F;
            }

            List<Form> forms = new List<Form>();

            // TODO add more forms here as tests are added
            if (packet.A1 != null)
            {
                var a1 = packet.A1.Convert(packet.Id, username, packetKind);
                forms.Add(a1);
            }

            if (packet.A3 != null)
            {
                var a3 = packet.A3.Convert(packet.Id, username, packetKind);
                forms.Add(a3);
            }
            if (packet.A4 != null)
            {
                var a4 = packet.A4.Convert(packet.Id, username, packetKind);
                forms.Add(a4);
            }
            if (packet.A4a != null)
            {
                var a4a = packet.A4a.Convert(packet.Id, username, packetKind);
                forms.Add(a4a);
            }
            if (packet.A5D2 != null)
            {
                var a5d2 = packet.A5D2.Convert(packet.Id, username, packetKind);
                forms.Add(a5d2);
            }
            if (packet.B9 != null)
            {
                var B9 = packet.B9.Convert(packet.Id, username, packetKind);
                forms.Add(B9);
            }
            if (packet.D1a != null)
            {
                var D1a = packet.D1a.Convert(packet.Id, username, packetKind);
                forms.Add(D1a);
            }
            //DEVNOTE: visit constructor used needs an enum.packetKind, creating a variable to use for constuctor temporarily
            return new Visit(packet.Id, packet.VISITNUM, packet.ParticipationId, packet.FORMVER, packetKind, packet.VISIT_DATE, packet.INITIALS, PacketStatus.Pending, packet.CreatedAt, packet.CreatedBy, packet.ModifiedBy, packet.DeletedBy, packet.IsDeleted, forms);
        }
        public async Task<Dictionary<string, string?>> GetFormVariableValues(string username, int visitId, string[] formKinds, string[] variableNames)
        {
            throw new NotImplementedException();
        }

    }
}

