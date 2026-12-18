using System;
using CsvHelper.Configuration.Attributes;
using UDS.Net.Services.DomainModels;

namespace UDS.Net.Forms.Records
{
    public record D1cRecord(Form form) : FormRecord(form)
    {
        [Name("frmdated1c")]
        public string? FrmDate => base.FrmDateExport;

        [Name("initialsd1c")]
        public string? Initials => base.InitialsExport;

        [Name("langd1c")]
        public int? Lang => base.LangExport;

        [Name("moded1c")]
        public int Mode => base.ModeExport;

        [Name("d1cnot")]
        public int? Not => base.NotExport;
    }
}

