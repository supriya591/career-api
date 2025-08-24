using CareerPortalApi.Models;
using CareerPortalApi.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace CareerPortalApi.Repositories
{
    public interface ICareerRepository
    {
       
            Task<IEnumerable<Career>> GetAllActiveCareersAsync();
            Task<Career?> AddCareerAsync(CareerCreateDto careerDto);
        
    }
}
