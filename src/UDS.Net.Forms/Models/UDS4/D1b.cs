using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UDS.Net.Forms.DataAnnotations;

namespace UDS.Net.Forms.Models.UDS4

{
    public class D1b : FormModel
    {
        [RequiredOnFinalized(ErrorMessage = "Please specify if any biomarker results were used to support the current etiological diagnosis.")]
        [Display(Name = "Were any biomarker results used to support the current etiological diagnosis?")]
        public int? BIOMARKDX { get; set; }

        [RequiredIf(nameof(BIOMARKDX), "1", ErrorMessage = "Please indicate.")]
        [Display(Name = "Fluid Biomarkers - Were fluid biomarkers used for assessing the etiological diagnosis?")]
        public int? FLUIDBIOM { get; set; }

        [NotMapped]
        [RequiredIf(nameof(FLUIDBIOM), "1", ErrorMessage = "At least one blood-based biomarker must be assessed.")]
        [RequiredIf(nameof(FLUIDBIOM), "3", ErrorMessage = "At least one blood-based biomarker must be assessed.")]
        public bool? BloodBiomarkersValidation
        {
            get
            {
                if (BLOODAD == 8 && BLOODFTLD == 8 && BLOODLBD == 8 && BLOODOTH == 8)
                    return null;

                return true;
            }

        }

        [RequiredIfRegex(nameof(FLUIDBIOM), "(1|3)", ErrorMessage = "Please indicate.")]
        [Display(Name = "Consistent with AD")]
        public int? BLOODAD { get; set; }

        [RequiredIfRegex(nameof(FLUIDBIOM), "(1|3)", ErrorMessage = "Please indicate.")]
        [Display(Name = "Consistent with FTLD")]
        public int? BLOODFTLD { get; set; }

        [RequiredIfRegex(nameof(FLUIDBIOM), "(1|3)", ErrorMessage = "Please indicate.")]
        [Display(Name = "Consistent with LBD")]
        public int? BLOODLBD { get; set; }

        [RequiredIfRegex(nameof(FLUIDBIOM), "(1|3)", ErrorMessage = "Please indicate.")]
        [Display(Name = "Consistent with other etiology")]
        public int? BLOODOTH { get; set; }

        [RequiredIfRegex(nameof(BLOODOTH), "(0|1|9)", ErrorMessage = "Specify other etiology assessed by blood-based biomarkers.")]
        [Display(Name = "Consistent with other etiology (specify)")]
        [MaxLength(60)]
        public string? BLOODOTHX { get; set; }

        [RequiredIfRange(nameof(FLUIDBIOM), 2, 3, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with AD")]
        public int? CSFAD { get; set; }

        [RequiredIfRange(nameof(FLUIDBIOM), 2, 3, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with FTLD")]
        public int? CSFFTLD { get; set; }

        [RequiredIfRange(nameof(FLUIDBIOM), 2, 3, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with LBD")]
        public int? CSFLBD { get; set; }

        [RequiredIfRange(nameof(FLUIDBIOM), 2, 3, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with other etiology")]
        public int? CSFOTH { get; set; }

        [RequiredIfRegex(nameof(CSFOTH), "(0|1|9)", ErrorMessage = "Specify other etiology assessed by CSF-based biomarkers.")]
        [Display(Name = "Consistent with other etiology (specify)")]
        [MaxLength(60)]
        public string? CSFOTHX { get; set; }

        [RequiredIfRange(nameof(FLUIDBIOM), 0, 3, ErrorMessage = "Please specify.")]
        [Display(Name = "Imaging - Was imaging used for assessing etiological diagnosis?")]
        public int? IMAGINGDX { get; set; }

        [NotMapped]
        [RequiredIf(nameof(IMAGINGDX), "1", ErrorMessage = "At least one imaging modality must be assessed.")]
        [RequiredIf(nameof(IMAGINGDX), "3", ErrorMessage = "At least one imaging modality must be assessed.")]
        public bool? ImagingModalitiesValidation
        {
            get
            {
                if ((PETDX != 1 && PETDX != 2) &&
                    (FDGPETDX != 1 && FDGPETDX != 2) &&
                    (DATSCANDX != 1 && DATSCANDX != 2) &&
                    (TRACOTHDX != 1 && TRACOTHDX != 2))
                    return null;
                return true;
            }
        }

        [RequiredIfRegex(nameof(IMAGINGDX), "(1|3)", ErrorMessage = "Please indicate.")]
        [Display(Name = "Tracer-based PET - Were tracer-based PET measures used in assessing an etiological diagnosis?")]
        public int? PETDX { get; set; }

        [RequiredIfRange(nameof(PETDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Elevated amyloid")]
        public int? AMYLPET { get; set; }

        [NotMapped]
        [RequiredIf(nameof(PETDX), "1", ErrorMessage = "Either AMYLPET or TAUPET must not be 8.")]
        [RequiredIf(nameof(PETDX), "2", ErrorMessage = "Either AMYLPET or TAUPET must not be 8.")]
        public bool? SPECTValidation
        {
            get
            {
                if (AMYLPET != null && TAUPET != null)
                {
                    if (AMYLPET != 8 || TAUPET != 8)
                    {
                        return true;
                    }
                }
                return null;
            }
        }

        [RequiredIfRange(nameof(PETDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Elevated tau pathology")]
        public int? TAUPET { get; set; }

        [RequiredIfRegex(nameof(IMAGINGDX), "(1|3)", ErrorMessage = "Please specify.")]
        [Display(Name = "FDG PET - Was FDG PET data or information used to support an etiological diagnosis?")]
        public int? FDGPETDX { get; set; }

        [NotMapped]
        [RequiredIf(nameof(FDGPETDX), "1", ErrorMessage = "At least one etiology must be assessed")]
        [RequiredIf(nameof(FDGPETDX), "2", ErrorMessage = "At least one etiology must be assessed")]
        public bool? FDGEtiologyValidation
        {
            get
            {
                if (FDGAD != null && FDGFTLD != null && FDGLBD != null && FDGOTH != null)
                {
                    if (FDGAD != 8 || FDGFTLD != 8 || FDGLBD != 8 || FDGOTH != 8)
                    {
                        return true;
                    }
                }
                return null;
            }
        }

        [RequiredIfRange(nameof(FDGPETDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with AD")]
        public int? FDGAD { get; set; }

        [RequiredIfRange(nameof(FDGPETDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with FTLD")]
        public int? FDGFTLD { get; set; }

        [RequiredIfRange(nameof(FDGPETDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with LBD")]
        public int? FDGLBD { get; set; }

        [RequiredIfRange(nameof(FDGPETDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with other etiology")]
        public int? FDGOTH { get; set; }

        [RequiredIfRegex(nameof(FDGOTH), "(0|1|9)", ErrorMessage = "Specify other etiology assessed by FDG PET.")]
        [Display(Name = "Consistent with other etiology (specify)")]
        [MaxLength(60)]
        public string? FDGOTHX { get; set; }

        [RequiredIfRegex(nameof(IMAGINGDX), "(1|3)", ErrorMessage = "Please specify.")]
        [Display(Name = "Dopamine Transporter (DAT) Scan - Was DAT Scan data or information used to support an etiological diagnosis?")]
        public int? DATSCANDX { get; set; }

        [RequiredIfRegex(nameof(IMAGINGDX), "(1|3)", ErrorMessage = "Please specify.")]
        [Display(Name = "Other tracer-based imaging - Were other tracer-based imaging used to support an etiological diagnosis?")]
        public int? TRACOTHDX { get; set; }

        [NotMapped]
        [RequiredIf(nameof(TRACOTHDX), "1", ErrorMessage = "At least one etiology must be assessed. TRACERAD, TRACERFTLD, TRACERLBD, or TRACEROTH can not all be 8.")]
        [RequiredIf(nameof(TRACOTHDX), "2", ErrorMessage = "At least one etiology must be assessed. TRACERAD, TRACERFTLD, TRACERLBD, or TRACEROTH can not all be 8.")]
        public bool? TracerModalitiesValidation => (TRACERAD == 8 && TRACERFTLD == 8 && TRACERLBD == 8 && TRACEROTH == 8) ? null : true;

        [RequiredIfRange(nameof(TRACOTHDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "(specify)")]
        [MaxLength(60)]
        public string? TRACOTHDXX { get; set; }

        [RequiredIfRange(nameof(TRACOTHDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with AD")]
        public int? TRACERAD { get; set; }

        [RequiredIfRange(nameof(TRACOTHDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with FTLD")]
        public int? TRACERFTLD { get; set; }

        [RequiredIfRange(nameof(TRACOTHDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with LBD")]
        public int? TRACERLBD { get; set; }

        [RequiredIfRange(nameof(TRACOTHDX), 1, 2, ErrorMessage = "Please specify.")]
        [Display(Name = "Consistent with other etiology")]
        public int? TRACEROTH { get; set; }

        [Display(Name = "Consistent with other etiology (specify)")]
        [RequiredIfRegex(nameof(TRACEROTH), "(0|1|9)", ErrorMessage = "Specify other etiology assessed by other tracer-based imaging.")]
        [MaxLength(60)]
        public string? TRACEROTHX { get; set; }

        // TODO need custom validation property to check against TRACOTHDX scenarios and TRACERAD, TRACERFTLD, TRACERLBD, TRACEROTH

        [Display(Name = "Structural Imaging (i.e., MRI or CT) - Was structural imaging data or information used to support an etiological diagnosis?")]
        [RequiredIfRange(nameof(IMAGINGDX), 2, 3, ErrorMessage = "Please specify.")]
        public int? STRUCTDX { get; set; }

        [Display(Name = "Atrophy pattern consistent with AD")]
        [RequiredIfRange(nameof(STRUCTDX), 1, 2, ErrorMessage = "Please specify if imaging consistent with AD.")]
        public int? STRUCTAD { get; set; }

        [NotMapped]
        [RequiredIf(nameof(STRUCTDX), "1", ErrorMessage = "STRUCTAD, STRUCTFTLD, or STRUCTCVD can not all be 8.")]
        [RequiredIf(nameof(STRUCTDX), "2", ErrorMessage = "STRUCTAD, STRUCTFTLD, or STRUCTCVD can not all be 8.")]
        public bool? STRUCTEtiologyValidation
        {
            get
            {
                if (STRUCTAD.HasValue && STRUCTFTLD.HasValue && STRUCTCVD.HasValue)
                {
                    if (STRUCTAD != 8 || STRUCTFTLD != 8 || STRUCTCVD != 8)
                        return true;
                }
                return null;
            }
        }

        [Display(Name = "Atrophy pattern consistent with FTLD")]
        [RequiredIfRange(nameof(STRUCTDX), 1, 2, ErrorMessage = "Please specify if imaging consistent with FTLD.")]
        public int? STRUCTFTLD { get; set; }

        [Display(Name = "Consistent with cerebrovascular disease (CVD)")]
        [RequiredIfRange(nameof(STRUCTDX), 1, 2, ErrorMessage = "Please specify if imaging consistent with CVD.")]
        public int? STRUCTCVD { get; set; }

        // If STRUCTCVD is 1, then at least one value from IMAGLINF, IMAGLAC, IMAGMACH, IMAGMICH, IMAGWMH must not be 8
        [RequiredIf(nameof(STRUCTCVD), "1", ErrorMessage = "If there is evidence for CVD on imaging, at least one of 7a3a - 7a3e must not be 8 - Not assessed")]
        [NotMapped]
        public bool? STRUCTCVDFindingsValidation
        {
            get
            {
                var STRUCTCVDFindingsCount = 0;

                if (IMAGLINF.HasValue && IMAGLINF.Value == 8) STRUCTCVDFindingsCount++;
                if (IMAGLAC.HasValue && IMAGLAC.Value == 8) STRUCTCVDFindingsCount++;
                if (IMAGMACH.HasValue && IMAGMACH.Value == 8) STRUCTCVDFindingsCount++;
                if (IMAGMICH.HasValue && IMAGMICH.Value == 8) STRUCTCVDFindingsCount++;
                if (IMAGWMH.HasValue && IMAGWMH.Value == 8) STRUCTCVDFindingsCount++;

                if (STRUCTCVDFindingsCount == 5) return null;

                return true;
            }
        }

        [Display(Name = "Large vessel infarct(s)")]
        [RequiredIf(nameof(STRUCTCVD), "1", ErrorMessage = "Please indicate large vessel infarct(s).")]
        public int? IMAGLINF { get; set; }

        [Display(Name = "Lacunar infarct(s)")]
        [RequiredIf(nameof(STRUCTCVD), "1", ErrorMessage = "Please indicate lacunar infarct(s).")]
        public int? IMAGLAC { get; set; }

        [Display(Name = "Macrohemorrhage(s)")]
        [RequiredIf(nameof(STRUCTCVD), "1", ErrorMessage = "Please indicate macrohemorrhage(s).")]
        public int? IMAGMACH { get; set; }

        [Display(Name = "Microhemorrhage(s)")]
        [RequiredIf(nameof(STRUCTCVD), "1", ErrorMessage = "Please indicate microphemorrhage(s).")]
        public int? IMAGMICH { get; set; }

        [Display(Name = "White matter hyperintensity")]
        [RequiredIf(nameof(STRUCTCVD), "1", ErrorMessage = "Please indicate white matter hyperintensity.")]
        public int? IMAGWMH { get; set; }

        // If IMAGWMH = 1 yes, choose severity
        [Display(Name = "White matter hyperintensity severity)")]
        [RequiredIf(nameof(IMAGWMH), "1", ErrorMessage = "Please indicate white matter hyperintensity severity.")]
        public int? IMAGWMHSEV { get; set; }

        [Display(Name = "Other biomarker modality - Was another biomarker modality used to support an etiological diagnosis?")]
        [RequiredIf(nameof(BIOMARKDX), "1", ErrorMessage = "Please indicate.")]
        public int? OTHBIOM1 { get; set; }

        [Display(Name = "(specify)")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        [MaxLength(60)]
        public string? OTHBIOMX1 { get; set; }

        [Display(Name = "Consistent with AD")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMAD1 { get; set; }

        [Display(Name = "Consistent with FTLD")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMFTLD1 { get; set; }

        [Display(Name = "Consistent with LBD")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMLBD1 { get; set; }

        [Display(Name = "Consistent with other etiology")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMOTH1 { get; set; }

        [Display(Name = "Consistent with other etiology (specify)")]
        [RequiredIfRegex(nameof(BIOMOTH1), "(0|1|9)", ErrorMessage = "Specify other etiology assessed by Q8 other biomarker modality.")]
        [MaxLength(60)]
        public string? BIOMOTHX1 { get; set; }

        [Display(Name = "Was another biomarker modality used to support an etiological diagnosis?")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? OTHBIOM2 { get; set; }

        [Display(Name = "(specify)")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        [MaxLength(60)]
        public string? OTHBIOMX2 { get; set; }

        [Display(Name = "Consistent with AD")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMAD2 { get; set; }

        [Display(Name = "Consistent with FTLD")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMFTLD2 { get; set; }

        [Display(Name = "Consistent with LBD")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMLBD2 { get; set; }

        [Display(Name = "Consistent with other etiology")]
        [RequiredIfRange(nameof(OTHBIOM1), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMOTH2 { get; set; }

        [Display(Name = "Consistent with other etiology (specify)")]
        [RequiredIfRegex(nameof(BIOMOTH2), "(0|1|9)", ErrorMessage = "Specify other etiology assessed by Q9 another biomarker modality.")]
        [MaxLength(60)]
        public string? BIOMOTHX2 { get; set; }

        [Display(Name = "Was another biomarker modality used to support an etiological diagnosis?")]
        [RequiredIfRange(nameof(OTHBIOM2), 1, 2, ErrorMessage = "Please specify.")]
        public int? OTHBIOM3 { get; set; }

        [Display(Name = "(specify)")]
        [RequiredIfRange(nameof(OTHBIOM3), 1, 2, ErrorMessage = "Please specify.")]
        [MaxLength(60)]
        public string? OTHBIOMX3 { get; set; }

        [Display(Name = "Consistent with AD")]
        [RequiredIfRange(nameof(OTHBIOM3), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMAD3 { get; set; }

        [Display(Name = "Consistent with FTLD")]
        [RequiredIfRange(nameof(OTHBIOM3), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMFTLD3 { get; set; }

        [Display(Name = "Consistent with LBD")]
        [RequiredIfRange(nameof(OTHBIOM3), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMLBD3 { get; set; }

        [Display(Name = "Consistent with other etiology")]
        [RequiredIfRange(nameof(OTHBIOM3), 1, 2, ErrorMessage = "Please specify.")]
        public int? BIOMOTH3 { get; set; }

        [Display(Name = "Consistent with other etiology (specify)")]
        [RequiredIfRegex(nameof(BIOMOTH3), "(0|1|9)", ErrorMessage = "Specify other etiology assessed by Q10 another biomarker modality.")]
        [MaxLength(60)]
        public string? BIOMOTHX3 { get; set; }

        [Display(Name = "Is there an autosomal dominant pathogenic variant to support an etiological diagnosis?")]
        [RequiredIf(nameof(BIOMARKDX), "1", ErrorMessage = "Please indicate.")]
        public int? AUTDOMMUT { get; set; }

        [Display(Name = "Alzheimer's disease")]
        public bool? ALZDIS { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Alzheimer's disease")]
        public int? ALZDISIF { get; set; }

        [Display(Name = "Lewy body disease")]
        public bool? LBDIS { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Lewy body disease")]
        public int? LBDIF { get; set; }

        [Display(Name = "Frontotemporal lobar degeneration")]
        public bool? FTLD { get; set; }

        [RequiredIf(nameof(FTLD), "True", ErrorMessage = "Please select one.")]
        [NotMapped]
        public bool? FTLDIndicated
        {
            get
            {
                int counter = 0;
                if (PSP == true)
                {
                    counter++;
                }
                if (CORT == true)
                {
                    counter++;
                }
                if (FTLDMO == true)
                {
                    counter++;
                }
                if (FTLDNOS == true)
                {
                    counter++;
                }
                if (counter == 1)
                {
                    return true;
                }
                return null;
            }
        }

        [Display(Name = "Primary supranuclear palsy (PSP)")]
        public bool? PSP { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Primary supranuclear palsy (PSP)")]
        public int? PSPIF { get; set; }

        [Display(Name = "Corticobasal degeneration (CBD)")]
        public bool? CORT { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Corticobasal degeneration (CBD)")]
        public int? CORTIF { get; set; }

        [Display(Name = "FTLD with motor neuron disease")]
        public bool? FTLDMO { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - FTLD with motor neuron disease")]
        public int? FTLDMOIF { get; set; }

        [Display(Name = "FTLD not otherwise specified (NOS)")]
        public bool? FTLDNOS { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - FTLD not otherwise specified (NOS)")]
        public int? FTLDNOIF { get; set; }

        [Display(Name = "If FTLD (QUESTION 14) is present, specify FTLD subtype:")]
        [RequiredIf(nameof(FTLD), "True", ErrorMessage = "Please select one.")]
        public int? FTLDSUBT { get; set; }

        [Display(Name = "Other FTLD subtype (specify)")]
        [RequiredIf(nameof(FTLDSUBT), "3", ErrorMessage = "Please indicate.")]
        [MaxLength(60)]
        public string? FTLDSUBX { get; set; }

        [Display(Name = "Vascular brain injury (based on clinical and imaging evidence according to your Center's standards)")]
        public bool? CVD { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Vascular brain injury")]
        public int? CVDIF { get; set; }

        [Display(Name = "Multiple system atrophy")]
        public bool? MSA { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Multiple system atrophy")]
        public int? MSAIF { get; set; }

        [Display(Name = "Chronic traumatic encephalopathy")]
        public bool? CTE { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Chronic traumatic encephalopathy")]
        public int? CTEIF { get; set; }

        [Display(Name = "If CTE (QUESTION 17) is present, specify certainty:")]
        [RequiredIf(nameof(CTE), "True", ErrorMessage = "Value required")]
        public int? CTECERT { get; set; }

        [Display(Name = "Down syndrome")]
        public bool? DOWNS { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Down syndrome")]
        public int? DOWNSIF { get; set; }

        [Display(Name = "Huntington's disease")]
        public bool? HUNT { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Huntington's disease")]
        public int? HUNTIF { get; set; }

        [Display(Name = "Prion disease (CJD, other)")]
        public bool? PRION { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Prion disease (CJD, other)")]
        public int? PRIONIF { get; set; }

        [Display(Name = "Cerebral amyloid angiopathy")]
        public bool? CAA { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Cerebral amyloid angiopathy")]
        public int? CAAIF { get; set; }

        [Display(Name = "LATE: Limbic-predominant age-related TDP-43 encephalopathy")]
        public bool? LATE { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - LATE")]
        public int? LATEIF { get; set; }

        [Display(Name = "Other")]
        public bool? OTHCOG { get; set; }

        [Display(Name = "Primary, contributing, or non-contributing - Other")]
        public int? OTHCOGIF { get; set; }

        [Display(Name = "Other (specify)")]
        [RequiredIf(nameof(OTHCOG), "True", ErrorMessage = "Please indicate.")]
        [MaxLength(60)]
        public string? OTHCOGX { get; set; }

        [NotMapped]
        [RequiredIf(nameof(FLUIDBIOM), "2", ErrorMessage = "At least one etiology must be assessed. CSFAD, CSFFTLD, CSFLBD, or CSFOTH can not all be 8.")]
        [RequiredIf(nameof(FLUIDBIOM), "3", ErrorMessage = "At least one etiology must be assessed. CSFAD, CSFFTLD, CSFLBD, or CSFOTH can not all be 8.")]
        public bool? CSFBiomarkersValidation
        {
            get
            {
                if (CSFAD == 8 &&
                    CSFFTLD == 8 &&
                    CSFLBD == 8 &&
                    CSFOTH == 8)
                {
                    return null;
                }
                return true;
            }
        }

        [RequiredOnFinalized(ErrorMessage = "Only one diagnosis should be selected as Primary.")]
        [NotMapped]
        public bool? PrimaryDiagnosesIndicated
        {
            get
            {
                int counter = 0;
                if (ALZDISIF == 1)
                {
                    counter++;
                }
                if (LBDIF == 1)
                {
                    counter++;
                }
                if (PSPIF == 1)
                {
                    counter++;
                }
                if (CORTIF == 1)
                {
                    counter++;
                }
                if (FTLDMOIF == 1)
                {
                    counter++;
                }
                if (FTLDNOIF == 1)
                {
                    counter++;
                }
                if (CVDIF == 1)
                {
                    counter++;
                }
                if (MSAIF == 1)
                {
                    counter++;
                }
                if (CTEIF == 1)
                {
                    counter++;
                }
                if (DOWNSIF == 1)
                {
                    counter++;
                }
                if (HUNTIF == 1)
                {
                    counter++;
                }
                if (PRIONIF == 1)
                {
                    counter++;
                }
                if (CAAIF == 1)
                {
                    counter++;
                }
                if (LATEIF == 1)
                {
                    counter++;
                }
                if (OTHCOGIF == 1)
                {
                    counter++;
                }
                if (counter <= 1)
                {
                    return true;
                }
                return null;
            }
        }
        [RequiredIf(nameof(OTHBIOM1), "1", ErrorMessage = "If BIOMAD1, BIOMIFTLD1, BIOMLBD1, BIOMOTH1 are selected then at least one must not be 8.")]
        [RequiredIf(nameof(OTHBIOM1), "2", ErrorMessage = "If BIOMAD1, BIOMIFTLD1, BIOMLBD1, BIOMOTH1 are selected then at least one must not be 8.")]
        [NotMapped]
        public bool? BiomarkerValidation
        {
            get
            {
                var values = new[] { BIOMAD1, BIOMFTLD1, BIOMLBD1, BIOMOTH1 };

                int notAssessedCount = values.Count(v => v.HasValue && v.Value == 8);

                return notAssessedCount == 4 ? null : true;
            }
        }

        [RequiredIf(nameof(OTHBIOM2), "1", ErrorMessage = "If BIOMAD2, BIOMIFTLD2, BIOMLBD2, BIOMOTH2 are selected then at least one must not be 8.")]
        [RequiredIf(nameof(OTHBIOM2), "2", ErrorMessage = "If BIOMAD2, BIOMIFTLD2, BIOMLBD2, BIOMOTH2 are selected then at least one must not be 8.")]
        [NotMapped]
        public bool? Biomarker2Validation
        {
            get
            {
                var values = new[] { BIOMAD2, BIOMFTLD2, BIOMLBD2, BIOMOTH2 };

                int notAssessedCount = values.Count(v => v.HasValue && v.Value == 8);

                return notAssessedCount == 4 ? null : true;
            }
        }

        [RequiredIf(nameof(OTHBIOM3), "1", ErrorMessage = "If BIOMAD3, BIOMIFTLD3, BIOMLBD3, BIOMOTH3 are selected then at least one must not be 8.")]
        [RequiredIf(nameof(OTHBIOM3), "2", ErrorMessage = "If BIOMAD3, BIOMIFTLD3, BIOMLBD3, BIOMOTH3 are selected then at least one must not be 8.")]
        [NotMapped]
        public bool? Biomarker3Validation
        {
            get
            {
                var values = new[] { BIOMAD3, BIOMFTLD3, BIOMLBD3, BIOMOTH3 };

                int notAssessedCount = values.Count(v => v.HasValue && v.Value == 8);

                return notAssessedCount == 4 ? null : true;
            }
        }

        [NotMapped]
        public int? NormalCognition { get; set; }


        [RequiredOnFinalized(ErrorMessage = "Please ensure all etiological diagnoses are correctly classified.")]
        [NotMapped]
        public bool? EtiologicalValidation
        {
            get
            {
                // Only validate etiologies when NORMCOG = 0.
                if (NormalCognition != 0)
                    return true;

                int presentCount = 0;
                int primaryCount = 0;

                bool valid = true;

                // Alzheimer's Disease
                valid &= ValidateEtiology(ALZDIS, ALZDISIF, true, ref presentCount, ref primaryCount);

                // Lewy Body
                valid &= ValidateEtiology(LBDIS, LBDIF, true, ref presentCount, ref primaryCount);

                // Remaining etiologies
                valid &= ValidateEtiology(PSP, PSPIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(CORT, CORTIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(FTLDMO, FTLDMOIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(FTLDNOS, FTLDNOIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(CVD, CVDIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(MSA, MSAIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(CTE, CTEIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(DOWNS, DOWNSIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(HUNT, HUNTIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(PRION, PRIONIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(CAA, CAAIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(LATE, LATEIF, false, ref presentCount, ref primaryCount);

                valid &= ValidateEtiology(OTHCOG, OTHCOGIF, false, ref presentCount, ref primaryCount);

                // At least one etiology must be Present.
                if (presentCount == 0)
                    return null;

                // Exactly one etiology must be Primary.
                if (primaryCount != 1)
                    return null;

                return valid ? true : null;
            }
        }
        private static bool ValidateEtiology(bool? present, int? classification, bool cannotBeNonContributing, ref int presentCount, ref int primaryCount)
        {
            if (present != true)
                return true;

            presentCount++;

            if (classification == null)
                return false;

            switch (classification)
            {
                case 1: // Primary
                    primaryCount++;
                    return true;

                case 2: // Contributing
                    return true;

                case 3: // Non-contributing
                    return !cannotBeNonContributing;

                default:
                    return false;
            }
        }
        public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            foreach (var result in base.Validate(validationContext))
            {
                yield return result;
            }

            yield break;
        }
    }
}