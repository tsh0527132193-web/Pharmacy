using System.Collections.ObjectModel;
using Pharmacy.DTO;

namespace Pharmacy.WPF
{
    public static class SampleData
    {
        public static ObservableCollection<CategoryDTO> Categories { get; } = new ObservableCollection<CategoryDTO>
        {
            new CategoryDTO { Id = 1, Name = "Painkillers", MedicinesCount = 1 },
            new CategoryDTO { Id = 2, Name = "Vitamins",    MedicinesCount = 1 },
            new CategoryDTO { Id = 3, Name = "Antibiotics", MedicinesCount = 1 }
        };
    }
}