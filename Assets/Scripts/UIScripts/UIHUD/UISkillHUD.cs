using System.Collections.Generic;
using System.Linq;
using System.Text;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;

public class UISkillHUD : UIBase
{
    #region Fields

    public List<SkillSlot> _skillSlots;
    public SkillSlot _skillSlotpre;
    public SkillSlot _skillSlotCurent;
    public GameObject _contentSkill;
    //public List<SkillSlot> _skillSlots;
    #endregion

    #region Unity Lifecycle

    public override void Init()
    {
        base.Init();
        GetSkillBar();
    }

    protected override void OnEnable() => base.OnEnable();
    protected override void OnDisable() => base.OnDisable();
    protected override void OnDestroy() => base.OnDestroy();

    #endregion

    #region UIBase Overrides

    public override void Open() => base.Open();
    public override void Close() => base.Close();
    public override void OpenMe() => base.OpenMe();
    public override void CloseMe() => base.CloseMe();
    public override void SetUITarget() => base.SetUITarget();
    public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

    public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
    {
        base.ShowInfoItem(sb, item, skill, itemSlot);
    }

    #endregion

    #region Skill Logic
    public void GetSkillBar()
    {
        for (int i = 0; i < GameData.Instance._DataMain._skillbar.Count; i++)
        {
            var newo = Instantiate(_skillSlotpre, _contentSkill.transform);
            newo.idSkill = GameData.Instance._DataMain._skillbar[i];
            newo._count.text = $"{i + 1}";
            newo.Init();
            foreach (var data in GameData.Instance._DataMain._Skills)
            {
                if (data._Id == GameData.Instance._DataMain._skillbar[i])
                {
                    if (data._timeBar > 0)
                    {
                        newo.SetCoolDown(data._timeBar);
                    }
                }
            }
            if (newo.idSkill != -1)
            {
                newo.gameObject.SetActive(true);

            }
            _skillSlots.Add(newo);
        }
    }
   /* public void GetSkillBar()
    {
        for (int i = 0; i < GameData.Instance._DataMain._skillbar.Count; i++)
        {
            int skillId = GameData.Instance._DataMain._skillbar[i];
            _skillSlots[i].idSkill = skillId;
            _skillSlots[i].Init();

            var skillData = GameData.Instance._DataMain._Skills.FirstOrDefault(s => s._Id == skillId);
            if (skillData != null && skillData._timeBar > 0)
            {
                _skillSlots[i].SetCoolDown(skillData._timeBar);
            }

            if (skillId != -1)
            {
                _skillSlots[i].gameObject.SetActive(true);
            }

            // Cảnh báo: Đoạn này có thể bị lỗi logic nếu Add chính phần tử đã có → gây trùng dữ liệu
            // Có thể bỏ dòng này nếu _skillSlots đã chứa sẵn đúng số lượng và thứ tự
            _skillSlots.Add(_skillSlots[i]);
        }
    }*/

    public void SetCoolDownSkill(int id)
    {
        Skill skill = GameData.Instance._DataMain._Skills.FirstOrDefault(x => x._Id == id);
        if (skill == null) return;

        foreach (var slot in _skillSlots)
        {
            if (slot.idSkill == id)
            {
                slot.SetCoolDown(skill._coolDown);
            }
        }
    }

    #endregion
}
