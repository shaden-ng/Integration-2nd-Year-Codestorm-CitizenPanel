using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.LotteryManager;
using PanelApp.BL.UserManager;
using PanelApp.DAL.CriteriaRepository;

namespace PanelApp.BL.InvitationManager;

public class CriteriaManager : ICriteriaManager
{
    private readonly ICriteriaRepository _criteriaRepository;
    private readonly IUserManager _userManager;
    private readonly ILotteryManager _lotteryManager;

    public CriteriaManager(ICriteriaRepository criteriaRepository, IUserManager userManager, ILotteryManager lotteryManager)
    {
        _criteriaRepository = criteriaRepository;
        _userManager = userManager;
        _lotteryManager = lotteryManager;
    }

    // public ICollection<PanelCriteria> AddPanelCriteria(ICollection<Criteria> criterias, bool crossed/*, int target*/)
    // {
    //     List<PanelCriteria> panelCriteria = new List<PanelCriteria>();
    //
    //     foreach (var criteria in criterias)
    //     {
    //         PanelCriteria panelCrit = new PanelCriteria
    //         {
    //             Criterias = criterias,
    //             Crossed = crossed,
    //             // Target = target,
    //             // CurrentAmount = 0
    //         };
    //     
    //         //TODO validation
    //         _criteriaRepository.CreatePanelCriteria(panelCriteria);
    //     }
    //     
    //     return panelCriteria;
    // }


    public PanelCriteria AddPanelCriteria(List<Criteria> criterias)
    {
        PanelCriteria panelCriteria = new PanelCriteria
        {
            Criterias = criterias
        };

        foreach (var criteria in criterias)
        {
            foreach (var answerOption in criteria.AnswerOptions)
            {
                var citizenCharacteristic = new CitizenCharacteristic
                {
                    CharacteristicKey = criteria.CriteriaDescription.ToUpper(),
                    CharacteristicValue = answerOption.Description.ToUpper()
                };

                // Link it to the current criteria
                criteria.CitizenCharacteristic.Add(citizenCharacteristic);
            }
        }

        _criteriaRepository.CreatePanelCriteria(panelCriteria);
        return panelCriteria;
    }

    public IEnumerable<CitizenCharacteristic> GetKnownCharacterics(long candidateId)
    {
        return _criteriaRepository.GetKnownCharacterics(candidateId);
    }

    public Candidate ChangeCandidateCriteria(long candidateId, List<CitizenCharacteristic> unknownCharacteristics)
    {
        Candidate outdatedCandidate = _userManager.GetCandidate(candidateId);
        
        foreach (var charToLink in unknownCharacteristics)
        {
            var existingChar = _criteriaRepository.ReadCharacteristic(charToLink.CharacteristicKey, charToLink.CharacteristicValue);
            outdatedCandidate.Characteristics.Add(existingChar);
        }
        
        return _criteriaRepository.UpdateCandidateCriteria(outdatedCandidate);
    }

    public void AddCharacteristicToCriteria(Criteria criteria, string key, string value)
    {
        //Validatie: Bestaat de characteristic al?
        CitizenCharacteristic characteristic =
            _criteriaRepository.ReadCharacteristic(key.ToUpper(), value.ToUpper());
        if (characteristic == null)
        {
            characteristic = new CitizenCharacteristic
            {
                CharacteristicKey = key,
                CharacteristicValue = value
            };
            _criteriaRepository.CreateCitizenCharacteristics(characteristic);
        }
        criteria.CitizenCharacteristic.Add(characteristic);
    }

    public IEnumerable<Criteria> CrossCriteriaCharacteristics(List<Criteria> criterias)
    {
        var crossed = criterias.Where(c => c.Crossed);
        var input = crossed.Select(c => (c.CitizenCharacteristic.First(), c.Percentage)).ToList();
        criterias.RemoveAll(c => c.Crossed);
        foreach (var crossedCharacteristics in _lotteryManager.CrossCharacteristics(input))
        {
            string description = "";
            Criteria criteria = new Criteria
            {
                Percentage = crossedCharacteristics.percentage
            };
            foreach (var characteristic in crossedCharacteristics.characteristics)
            {
                AddCharacteristicToCriteria(criteria, characteristic.CharacteristicKey,characteristic.CharacteristicValue);
                description += characteristic.CharacteristicValue+"-";
            }
            criteria.CriteriaDescription = description.Substring(0,description.Length-1);//Trim the final '-' off
            criterias.Add(criteria);
        }
        return criterias;
    }
}