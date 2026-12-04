using JuliePro.Data;
using JuliePro.Models;
using JuliePro.Utility;
using JuliePro.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace JuliePro.Services
{
    public class TrainerService : ServiceBaseEF<Trainer>
    {
        private IImageFileManager fileManager;

        public TrainerService(JulieProDbContext dbContext, IImageFileManager fileManager) : base(dbContext)
        {
            this.fileManager = fileManager;
        }

        public async Task<Trainer> CreateAsync(Trainer model, IFormCollection form)
        {
            model.Photo = await fileManager.UploadImage(form, false, null);
            return await base.CreateAsync(model);
        }

        public async Task EditAsync(Trainer model, IFormCollection form)
        {
            var old = await _dbContext.Trainers.Where(x => x.Id == model.Id).Select(x => x.Photo).FirstOrDefaultAsync();
            model.Photo = await fileManager.UploadImage(form, true, old);
            await EditAsync(model);
        }

        public async Task<TrainerSearchViewModel> GetAllAsync(TrainerSearchViewModelFilter filter)
        {
            filter.VerifyProperties();//mets à null les éléments qui sont vides. 

            var result = new TrainerSearchViewModel(filter);

            // Pour l'instant, on affiche tout sur la même page, car la pagination n'est pas encore fonctionnelle
            int pageIndex = 0;
            int pageSize = 10000;
            // TODO: Remplacer les deux lignes précédentes par ce code une fois que vous commencez à implémenter la pagination
            //int pageIndex = filter.SelectedPageIndex;
            //int pageSize = filter.SelectedPageSize;

            // TODO: Ajouter les 5 filtres (nom, certification, certification center, genre, discipline) ici
            // Attention, les valeurs des filtres peuvent avoir la valeur nulle
            result.Items = await _dbContext.Trainers.ToPaginatedAsync(pageIndex, pageSize);
            var vadas = _dbContext.Trainers.Include(t => t.Discipline).AsQueryable();

            if (filter.SearchNameText != null)
                vadas = vadas.Where(t => t.FirstName.Contains(filter.SearchNameText)
                                      || t.LastName.Contains(filter.SearchNameText));

            if (filter.SelectedGender != null)
                vadas = vadas.Where(t => t.Genre == filter.SelectedGender);

            if (filter.SelectedDisciplineId != null)
                vadas = vadas.Where(t => t.Discipline_Id == filter.SelectedDisciplineId);

            if (filter.SelectedCertificationId != null)
                vadas = vadas.Where(t => t.TrainerCertifications
                                          .Any(tc => tc.Certification_Id == filter.SelectedCertificationId));

            if (filter.SelectedCertificationCenter != null)
                vadas = vadas.Where(t => t.TrainerCertifications
                                          .Any(tc => tc.Certification.CertificationCenter == filter.SelectedCertificationCenter));

            result.Items = await vadas.ToPaginatedAsync(pageIndex, pageSize);

            // Les SelectLists
            result.Disciplines = new SelectList(await _dbContext.Disciplines.ToListAsync(), "Id", "Name");
            result.Certifications = new SelectList(await _dbContext.Certifications.ToListAsync(), "Id", "FullTitle");
            result.CertificationCenters = new SelectList(
                await _dbContext.Certifications.Select(c => c.CertificationCenter).Distinct().ToListAsync());

            // Les tailles de page n'ont pas besoin d'être modifiées
            result.AvailablePageSizes = new SelectList(new List<int>() { 9, 12, 18, 21 });

            return result;
        }
    }
}
