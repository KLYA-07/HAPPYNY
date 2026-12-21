namespace Employment
{
    /// <summary>
    /// Должности сотрудников.
    /// </summary>
    public enum EmployeePosition
    {
        /// <summary>
        /// Менеджер.
        /// </summary>
        Manager,

        /// <summary>
        /// Учёный.
        /// </summary>
        Scientist,

        /// <summary>
        /// Инженер.
        /// </summary>
        Engineer
    }

    /// <summary>
    /// Описание должности сотрудника.
    /// </summary>
    /// <param name="Type">Тип должности.</param>
    /// <param name="Name">Название должности.</param>
    public sealed record Position(EmployeePosition Type, string Name);
}