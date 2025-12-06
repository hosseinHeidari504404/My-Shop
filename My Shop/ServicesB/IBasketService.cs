using DomainCore.Dtos.OrderItemDtos;
using DomainCore.Dtos.Z.Others;
using My_Shop.Models;

namespace My_Shop.ServicesB
{
    public interface IBasketService
    {
        Task<ResultDto<bool>> AddToBasket(int productId, int count, CancellationToken cancellationToken);
        Basket GetBasket();
        void Write(Basket basket);
        Task<ResultDto<bool>> ClearItem(int productId, CancellationToken cancellationToken);
        Task RemoveItem(int productId, CancellationToken cancellationToken);
        Task<ResultDto<bool>> IncreaseItem(int productId, CancellationToken cancellationToken);
        void DeleteBasket();
        Task<List<GetOrderItemDto>> GetBasketItems(CancellationToken cancellationToken);
        int GetOrderCount();
        int GetOrderItemCount(int productId);
    }
}
