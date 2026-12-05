namespace Pharmacy.DTO
{
    public class CategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MedicinesCount { get; set; }
    }
}