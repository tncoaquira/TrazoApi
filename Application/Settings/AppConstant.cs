namespace TrazoApi.Application.Settings
{
    public static class OrganizationStatus
    {
        public const string Active = "ACTIVO";
        public const string Inactive = "INACTIVO";
    }

    public static class FieldTypes
    {
        public const string Text = "TEXTO";
        public const string Number = "NUMERO";
        public const string Date = "FECHA";
        public const string Email = "EMAIL";
        public const string Checkbox = "CHECKBOX";
        public const string Radio = "RADIO";
        public const string Select = "SELECT";
        public const string TextArea = "AREA_TEXTO";
    }
    public static class NodeTypes
    {
        public const string StartEvent = "INICIO";
        public const string EndEvent = "FIN";
        public const string Process = "PROCESO";
        public const string Gateway = "CONDICION";
    }
    public static class ContainerTypes
    {
        public const string Table = "TABLA";
        public const string Group = "GRUPO";
    }

}