using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Core.Interfaces.Services;

namespace UserManagement.Business.Services
{
    public class InscriptionService : IInscriptionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InscriptionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

       public async  Task<ApiResponse<IEnumerable<InscriptionResponseDto>>> GetAllAsync()
        {
            try
            {
                var Inscriptions = await _unitOfWork.Inscriptions.GetAllAsync();
                var InscriptionDtos = _mapper.Map<IEnumerable<InscriptionResponseDto>>(Inscriptions);

                return ApiResponse<IEnumerable<InscriptionResponseDto>>.
                    SuccessResponse(InscriptionDtos,  $"Retrieved {InscriptionDtos.Count()}  Inscriptions");
            }
            catch (Exception)
            {
                return ApiResponse<IEnumerable<InscriptionResponseDto>>.
                    ErrorResponse("An error occurred while retrieving Inscriptions", 500);
            }
        }
        public async Task<ApiResponse<InscriptionResponseDto>> GetByIdAsync(int id)
        {
            try
            {
                if (id < 0)
                {
                    return ApiResponse<InscriptionResponseDto>.ErrorResponse(
                        "Invalid Inscription ID", 400);
                }

                var Inscription = await _unitOfWork.Inscriptions.GetByIdAsync(id);

                if (Inscription == null)
                {
                    return ApiResponse<InscriptionResponseDto>.NotFoundResponse(
                            $"Not Found Inscription");

                }
                var Inscriptiondto = _mapper.Map<InscriptionResponseDto>(Inscription);

                return ApiResponse<InscriptionResponseDto>.SuccessResponse(Inscriptiondto, "Inscription Founds successfully");
            }
            catch (Exception)
            {
                {
                    return ApiResponse<InscriptionResponseDto>.ErrorResponse(
                   "An error occurred while retrieving the Inscription", 500);

                }


            }



        }
        public async Task<ApiResponse<CreateInscriptionDto>> CreateAsync(CreateInscriptionDto dto)
        {
            try
            {
                if (dto == null)
                    return ApiResponse<CreateInscriptionDto>.ErrorResponse(
                        "Invalid Inscription ", 400);

               
                var inscription = _mapper.Map<Inscription>(dto);
                await _unitOfWork.Inscriptions.AddAsync(inscription);
                await _unitOfWork.SaveChangesAsync();


                return ApiResponse<CreateInscriptionDto>.SuccessResponse(dto,
                       $"inscription{inscription} created successfully");

            }
            catch (Exception ex)
            {

                Console.WriteLine($"[CreateInscriptionAsync ERROR] {ex.Message}\n{ex.StackTrace}");

                return ApiResponse<CreateInscriptionDto>.ErrorResponse(
                    $"An error occurred: {ex.Message}", 500);
            }
        }
        public async Task<ApiResponse<UpdateInscriptionDto>> UpdateAsync(int id, UpdateInscriptionDto dto)
        {
            try
            {
                if (id <= 0 || dto == null)
                {
                    return ApiResponse<UpdateInscriptionDto>.ErrorResponse(
                        "Invalid request data", 400);
                }

                var inscription = await _unitOfWork.Inscriptions.GetByIdAsync(id);

                if (inscription == null)
                {
                    return ApiResponse<UpdateInscriptionDto>.NotFoundResponse(
                        $"inscription with ID {id} not found");
                }
                inscription.Statut = dto.Statut;
                inscription.NombresPlaces = dto.NombresPlaces;
                inscription.MontantPaye = dto.MontantPaye;
                inscription.Confirmation = dto.Confirmation;
                inscription.EvenementId = dto.EvenementId;
                inscription.UserId = dto.UserId;

                _unitOfWork.Inscriptions.Update(inscription);
                await _unitOfWork.SaveChangesAsync();

                return ApiResponse<UpdateInscriptionDto>.SuccessResponse(dto, "Inscription mise à jour avec succès");
            }
            catch (Exception ex)
            {
                return ApiResponse<UpdateInscriptionDto>.ErrorResponse(
                    "An error occurred while updating the user", 500);
            }
        }
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Invalid INSCRIPTION ID", 400);
                }

                var inscription = await _unitOfWork.Inscriptions.GetByIdAsync(id);

                if (inscription == null)
                {
                    return ApiResponse<bool>.NotFoundResponse(
                        $"inscription with ID {id} not found");
                }

               

                _unitOfWork.Inscriptions.Update(inscription);
                await _unitOfWork.SaveChangesAsync();


                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "inscription deleted successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "An error occurred while deleting the inscription", 500);
            }
        }
    }
}