using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace CourseWork
{
    public enum Category
    {
        [Description("Обезболивающее")]
        PainRelief,

        [Description("Противовоспалительное")]
        AntiInflammatory,

        [Description("Антибиотик")]
        Antibiotic,

        [Description("Противовирусное")]
        Antiviral,

        [Description("Антигистаминное")]
        Allergy,

        [Description("Сердечно-сосудистое")]
        Cardio,

        [Description("ЖКТ")]
        Gastro,

        [Description("Гормональное")]
        Hormonal,

        [Description("Витамины")]
        Vitamins,

        [Description("Успокаивающее")]
        Sedative,

        [Description("Антисептик")]
        Antiseptic,

        [Description("Простуда/грипп")]
        CoughCold,

        [Description("Для кожи")]
        Dermatology,

        [Description("Ухо-горло-нос")]
        ENT,

        [Description("Прочее")]
        Other
    }
}
