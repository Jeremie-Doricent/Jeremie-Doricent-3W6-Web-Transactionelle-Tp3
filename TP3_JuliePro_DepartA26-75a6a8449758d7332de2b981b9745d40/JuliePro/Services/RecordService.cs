using JuliePro.Data;
using JuliePro.Models;
using JuliePro.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace JuliePro.Services
{
    public class RecordService : ServiceBaseEF<Record>
    {
        public RecordService(JulieProDbContext dbContext) : base(dbContext)
        {
        }

        // Construit le ViewModel avec les deux SelectList (Create et Edit)
        public async Task<RecordViewModel> GetViewModelAsync(Record? record = null)
        {
            var viewModel = new RecordViewModel();
            if (record != null)
            {
                viewModel.Record = record;
            }

            var disciplines = await _dbContext.Disciplines.ToListAsync();
            var trainers = await _dbContext.Trainers.ToListAsync();

            viewModel.Disciplines = new SelectList(disciplines, "Id", "Name", viewModel.Record.Discipline_Id);
            viewModel.Trainers = new SelectList(trainers, "Id", "FullName", viewModel.Record.Trainer_Id);

            return viewModel;
        }
    }
}