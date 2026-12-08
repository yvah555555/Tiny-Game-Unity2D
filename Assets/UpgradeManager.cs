using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Giao diện Bảng Nâng Cấp")]
    public GameObject upgradePanel;
    public Button[] optionButtons;
    public Text[] optionTitleTexts;
    public Text[] optionDescTexts;

    private struct UpgradeOption
    {
        public string title;
        public string description;
        public System.Action applyAction;
    }

    private List<UpgradeOption> allUpgrades = new List<UpgradeOption>();

    private void Awake()
    {
        Instance = this;
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
    }

    private void Start()
    {
        InitializeUpgrades();
    }

    private void InitializeUpgrades()
    {
        allUpgrades.Clear();

        allUpgrades.Add(new UpgradeOption
        {
            title = "Sức Mạnh Công Kích",
            description = "Tăng 25% sát thương đạn chính",
            applyAction = () =>
            {
                AutoWeapon weapon = PlayerController.Instance.GetComponent<AutoWeapon>();
                if (weapon != null) weapon.damage *= 1.25f;
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Xạ Kích Liên Thanh",
            description = "Tăng 20% tốc độ bắn đạn chính",
            applyAction = () =>
            {
                AutoWeapon weapon = PlayerController.Instance.GetComponent<AutoWeapon>();
                if (weapon != null) weapon.fireRate *= 1.2f;
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Đa Xạ",
            description = "Bắn thêm +1 tia đạn mỗi lượt",
            applyAction = () =>
            {
                AutoWeapon weapon = PlayerController.Instance.GetComponent<AutoWeapon>();
                if (weapon != null) weapon.projectileCount += 1;
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Đạn Xuyên Thấu",
            description = "Đạn xuyên qua thêm +1 mục tiêu",
            applyAction = () =>
            {
                AutoWeapon weapon = PlayerController.Instance.GetComponent<AutoWeapon>();
                if (weapon != null) weapon.pierceCount += 1;
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Nhãn Quan Chí Mạng",
            description = "Tăng +15% tỉ lệ bạo kích x2 sát thương",
            applyAction = () =>
            {
                AutoWeapon weapon = PlayerController.Instance.GetComponent<AutoWeapon>();
                if (weapon != null) weapon.critChance = Mathf.Clamp01(weapon.critChance + 0.15f);
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Phi Tiêu Hộ Thân",
            description = "Triệu hồi thêm +1 phi tiêu xoay quanh người",
            applyAction = () =>
            {
                OrbitWeapon orbit = PlayerController.Instance.GetComponent<OrbitWeapon>();
                if (orbit != null) orbit.AddOrb(1);
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Vòng Xoáy Cuồng Phong",
            description = "Tăng 30% tốc độ xoay của phi tiêu hộ thân",
            applyAction = () =>
            {
                OrbitWeapon orbit = PlayerController.Instance.GetComponent<OrbitWeapon>();
                if (orbit != null)
                {
                    if (orbit.count == 0) orbit.AddOrb(1);
                    else orbit.orbitSpeed *= 1.3f;
                }
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Lưỡi Dao Sắc Bén",
            description = "Tăng 35% sát thương phi tiêu hộ thân",
            applyAction = () =>
            {
                OrbitWeapon orbit = PlayerController.Instance.GetComponent<OrbitWeapon>();
                if (orbit != null)
                {
                    if (orbit.count == 0) orbit.AddOrb(1);
                    else orbit.UpdateDamage(1.35f);
                }
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Thân Pháp Ảnh Bộ",
            description = "Giảm 25% thời gian hồi chiêu Lướt (Space)",
            applyAction = () =>
            {
                PlayerController.Instance.dashCooldown *= 0.75f;
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Sinh Lực Dồi Dào",
            description = "Tăng +30 Máu tối đa và hồi 30 Máu",
            applyAction = () =>
            {
                PlayerController.Instance.maxHealth += 30f;
                PlayerController.Instance.Heal(30f);
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Bước Chân Thần Tốc",
            description = "Tăng 15% tốc độ di chuyển",
            applyAction = () =>
            {
                PlayerController.Instance.moveSpeed *= 1.15f;
            }
        });

        allUpgrades.Add(new UpgradeOption
        {
            title = "Nam Châm Kinh Nghiệm",
            description = "Tăng 40% phạm vi hút ngọc XP",
            applyAction = () =>
            {
                PlayerController.Instance.pickupRadius *= 1.4f;
            }
        });
    }

    public void ShowUpgradeOptions()
    {
        if (upgradePanel == null || optionButtons == null || optionButtons.Length == 0) return;

        Time.timeScale = 0f;
        upgradePanel.SetActive(true);

        List<UpgradeOption> pool = new List<UpgradeOption>(allUpgrades);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (pool.Count == 0) break;

            int randIndex = Random.Range(0, pool.Count);
            UpgradeOption chosen = pool[randIndex];
            pool.RemoveAt(randIndex);

            if (i < optionTitleTexts.Length && optionTitleTexts[i] != null)
                optionTitleTexts[i].text = chosen.title;

            if (i < optionDescTexts.Length && optionDescTexts[i] != null)
                optionDescTexts[i].text = chosen.description;

            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() =>
            {
                chosen.applyAction?.Invoke();
                CloseUpgradePanel();
            });
        }
    }

    private void CloseUpgradePanel()
    {
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
        Time.timeScale = 1f;
    }
}