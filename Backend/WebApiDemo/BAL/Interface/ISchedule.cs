using DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interface
{
    public interface ISchedule
    {
        Task<bool> AddSchedule(int doctorUserId, ScheduleDTO dto);
        Task<List<ScheduleDTO>> GetSchedules(int doctorUserId);
        Task<bool> DeleteSchedule(int scheduleId);
    }
}
