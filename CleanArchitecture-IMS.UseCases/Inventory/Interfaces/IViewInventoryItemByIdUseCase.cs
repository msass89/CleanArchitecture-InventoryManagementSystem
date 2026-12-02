using CleanArchitecture_IMS.CoreEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture_IMS.UseCases.Inventory.Interfaces
{
    public interface IViewInventoryItemByIdUseCase
    {
        Task<InventoryItem> ExecuteAsync(int id = 0);
    }
}
