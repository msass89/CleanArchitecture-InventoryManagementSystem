using CleanArchitecture_IMS.CoreEntities;

namespace CleanArchitecture_IMS.UseCases.Inventory.Interfaces
{
    public interface IEditInventoryItemUseCase
    {
        Task ExecuteAsync(InventoryItem inventoryItem);
    }
}