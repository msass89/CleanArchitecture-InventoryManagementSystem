using System;
using System.Collections.Generic;
using System.Text;
using CleanArchitecture_IMS.CoreEntities;
using CleanArchitecture_IMS.UseCases.Inventory.Interfaces;
using CleanArchitecture_IMS.UseCases.PluginInterfaces;

namespace CleanArchitecture_IMS.UseCases.Inventory
{
    public class ViewInventoryItemByIdUseCase : IViewInventoryItemByIdUseCase
    {
        private readonly IInventoryRepository inventoryRepository;

        public ViewInventoryItemByIdUseCase(IInventoryRepository inventoryRepository)
        {
            this.inventoryRepository = inventoryRepository;
        }

        public async Task<InventoryItem> ExecuteAsync(int id = 0)
        {
            return await inventoryRepository.GetInventoryItemById(id);
        }

    }
}
