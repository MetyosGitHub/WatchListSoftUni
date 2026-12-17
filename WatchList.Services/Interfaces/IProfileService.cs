using WatchList.Web.ViewModels.Profile;

namespace WatchList.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileViewModel?> GetProfileAsync(string userId);
    }
}