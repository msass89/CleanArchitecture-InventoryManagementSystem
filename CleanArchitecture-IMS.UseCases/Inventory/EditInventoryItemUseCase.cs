using System;
using System.Collections.Generic;
using System.Text;
using CleanArchitecture_IMS.CoreEntities;
using CleanArchitecture_IMS.UseCases.Inventory.Interfaces;
using CleanArchitecture_IMS.UseCases.PluginInterfaces;

namespace CleanArchitecture_IMS.UseCases.Inventory
{
    public class EditInventoryItemUseCase : IEditInventoryItemUseCase
    {
        private readonly IInventoryRepository inventoryRepository;

        public EditInventoryItemUseCase(IInventoryRepository inventoryRepository)
        {
            this.inventoryRepository = inventoryRepository;
        }

        public async Task ExecuteAsync(InventoryItem inventoryItem)
        {
            await this.inventoryRepository.EditInventoryItem(inventoryItem);
        }
    }
}
