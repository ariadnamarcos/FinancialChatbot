namespace FinancialChatBot.EnisaReport
{
    public class EnisaReportTemplate
    {
        public List<EnisaSection> Sections { get; set; }

        public EnisaReportTemplate()
        {
            Sections = new List<EnisaSection>();

            // Sección 1
            var sociedad = new EnisaSection("1. Información de la sociedad");
            sociedad.AddSubSection("1.1 Breve descripción de la sociedad y antecedentes", 5000,
                "Actividad de la empresa, descripción de los productos o servicios, elementos innovadores que incorporan y ventajas competitivas. Una breve memoria relativa a la empresa desde su constitución, detallando los principales hitos, los socios fundadores, las modificaciones sustanciales del accionariado, los cambios en la actividad o en el modelo de negocio y en los máximos ejecutivos, las etapas de expansión y recesión, las actividades de I+D+i, Patentes y Marcas Registradas, el mercado objetivo, etc. En su caso, información sobre las empresas vinculadas y/o participaciones y sus datos financieros básicos.\r\nProceso productivo en el caso de que la actividad esté basada en el desarrollo, producción y comercialización de un producto. Si es un servicio, al no existir proceso productivo como tal, se realizará una descripción técnica detallada de los procedimientos y las necesidades en las que se incurre al prestar el servicio concreto. En el caso de una empresa de nueva creación, se detallarán los motivos que han llevado a su creación y los principales hitos conseguidos hasta la fecha.\r\nPrimera frase: Describir el proyecto o empresa. Qué hacemos? Cómo lo hacemos?\r\nUn poco de History Telling. Cómo hemos llegado aquí? Por qué? Hitos conseguidos\r\nResumen global: Puntos fuertes del DAFO / Oportunidades\r\n");
            sociedad.AddSubSection("1.2. Comentarios a la fase de vida de la sociedad", 5000,
                "Fase del ciclo de vida de la empresa:\r\nSemilla: fase anterior al inicio de la producción (definición/diseño del producto/servicio, prueba de prototipos , etc). Todavía existe riesgo tecnológico.\r\nArranque: fase de desarrollo inicial y primera comercialización del producto/ servicio.\r\nOtras fases iniciales: fase que abarca el inicio del proceso de lanzamiento de la producción y/o distribución, hasta que llegue un nivel de facturación que permita la cobertura de todos sus costes.\r\nExpansión: fase de crecimiento de una empresa que ya tiene una posición en el mercado y busca un crecimiento (geográfico y/o en línea de productos), mediante el desarrollo de nuevos productos, el acceso a nuevos mercados, etc.\r\nImportante: Describir si la empresa factura. Describir las principales métricas de negocio: CAC, LTV, Captación, churn…\r\nDescribir la fase en la que estamos. Describir métricas. Profundizar en los Hitos. Facturación. Explicación \r\nFunnel. Barreras de entrada para otros competidores.\r\n");
            sociedad.AddSubSection("1.3. Comentarios al ciclo de vida del sector.",5000,
                "Situación en que se encuentra el sector en el que opera la empresa. Analizar las previsiones y el potencial de crecimiento del sector, respondiendo a preguntas tales como: ¿es un sector emergente, en expansión, maduro o en retroceso?, ¿es un sector concentrado o fragmentado? Explicar dicha situación y comprarla con su modelo de negocio.\r\nImportante: Mostrar evidencias que es un sector que se encuentra en crecimiento. Citar las fuentes.\r\nAnálisis de Porter. Información general del sector. Demostrar crecimiento del sector.\r\nCitar fuentes (informes, estudios, documentos oficiales, etc)\r\n");
            sociedad.AddSubSection("1.4. Modelo de negocio", 5000,
                "Pautas a seguir para atraer clientes, definir ofertas de producto e implementar estrategias, así como otras cuestiones vinculadas a la configuración de los recursos de la compañía: fijación de precios, elementos innovadores y ventajas competitivas (qué es lo que le hace diferente del resto de rivales empresariales), perspectivas de aceptación en el mercado, cómo crecer, modelo de obtención de beneficios.\r\nImportante: Describir de forma fácil las units economics del negocio\r\nDescripción del modelo de negocio\r\nB2B / B2C\r\nRobustez del modelo. Unit economics.\r\n");
            Sections.Add(sociedad);

            // Sección 2
            var mercado = new EnisaSection("2.1. Comentarios generales");
            mercado.AddSubSection("2.1 Mercado objetivo", 5000,
                "Aspectos generales sobre el entorno en que opera la empresa y el mercado de los productos/servicios que desarrolla, produce y comercializa. Tamaño actual del mercado, el porcentaje de crecimiento o decrecimiento del mismo, evolución histórica, concentración, diversificación, ubicación geográfica y los comportamientos de compra de los clientes potenciales (demanda). Responder a preguntas como: ¿existen factores que pueden afectar a la actual estructura de mercado de forma considerable?, ¿hay nuevas tendencias de la industria, factores socioeconómicos, tendencias demográficas, barreras de entrada?\r\nImportante: Mostrar evidencias que es un mercado grande y en crecimiento. Citar las fuentes.\r\n");
            mercado.AddSubSection("2.2 Comentarios sobre los proveedores", 3000,
                "Nombre de los principales proveedores que prestan servicios a la empresa, y su importancia para el proceso de producción y sistemas de control de calidad implementados.\r\nEscribir a tres proveedores. Hay que demostrar que se trabaja con los mejores pero que no son imprescindibles, es decir, que se pueden sustituir sin que afecte a la empresa (para demostrar que no estamos ligados a cambios de terceros)\r\n");
            mercado.AddSubSection("2.3 Comentarios sobre la competencia", 3000,
                "Nombre de los principales competidores, sus fortalezas y debilidades. Datos más significativos: localización, tamaño, las características de sus productos o servicios, sus precios, su calidad, la eficacia de su distribución, su cuota de mercado, sus políticas comerciales, etc. Análisis comparativo de las fortalezas y debilidades de los competidores.\r\nImportante: Mostrar los elementos de diferenciación y fortalezas respeto la competencia.\r\nBreve descripción de la competencia. Diferenciación, en qué somos mejores?\r\n");
            mercado.AddSubSection("2.3 Comentarios sobre los clientes", 3000,
                "Nombre de los principales clientes de la empresa y descripción de los más importantes. Cifras de clientes actuales y clientes potenciales más significativos. Citar la recurrencia y volumen de negocio asociado a cada cliente clave.\r\nMostrar cantidad importante (potencial). Si no tenemos clientes todavía, hacer una segmentación de clientes.\r\n");
            Sections.Add(mercado);

            // Sección 3
            var organization = new EnisaSection("Objetivo de la Inversión");
            mercado.AddSubSection("3.1. Objetivo de la inversión", 3000,
                "Finalidad de la nueva inversión y planificación de plazos de inicio y finalización.\r\nSe debe explicar cómo se invertirá tanto la ampliación de capital más el préstamo del Enisa.\r\n");
            mercado.AddSubSection("3.2. Detalle de las inversiones previstas", 5000,
                "Finalidad de la nueva inversión y planificación de plazos de inicio y finalización.\r\nSe debe explicar cómo se invertirá tanto la ampliación de capital más el préstamo del Enisa.\r\n");

            // Aquí seguirías con Organización, Inversión, Plan financiero, etc.
        }
    }
}
