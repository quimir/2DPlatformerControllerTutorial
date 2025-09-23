namespace Characters.Weapons.Components.ComponentData.EditorData
{
    public struct ValidationResult
    {
        public readonly string Message;
        public readonly ValidationLevel Level;

        public ValidationResult(string message, ValidationLevel level = ValidationLevel.Error)
        {
            Message = message;
            Level = level;
        }
    }
}