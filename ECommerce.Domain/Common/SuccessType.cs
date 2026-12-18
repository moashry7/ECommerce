namespace ECommerce.Domain.Common;
public enum SuccessType
{
    Ok = 0,        // 200:  (GET / PUT)
    Created,       // 201: (POST)
    NoContent      // 204: (DELETE)
}