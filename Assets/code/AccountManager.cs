using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class AccountManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject registerPanel;
    public GameObject loginPanel;
    public GameObject successPanel;

    [Header("Register Inputs")]
    public TMP_InputField regUsername;
    public TMP_InputField regPassword;
    public TMP_InputField regEmail;
    public TMP_InputField regCharName;
    public TMP_InputField regPhone;
    public TextMeshProUGUI regErrorText;

    [Header("Login Inputs")]
    public TMP_InputField loginUsername;
    public TMP_InputField loginPassword;
    public TextMeshProUGUI loginErrorText;

    [Header("Success Panel Elements")]
    public TextMeshProUGUI successInfoText;

    private string filePath;

    void Start()
    {
        // --- 1. LƯU FILE VÀO THƯ MỤC DATA TRONG PROJECT ---
        string folderPath = Path.Combine(Application.dataPath, "Data");

        // Kiểm tra xem thư mục Data đã tồn tại chưa, nếu chưa thì tự động tạo
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // Đặt đường dẫn file account.txt nằm bên trong thư mục Data vừa tạo
        filePath = Path.Combine(folderPath, "account.txt");
        Debug.Log("Đường dẫn file account: " + filePath);

        // --- 2. CÀI ĐẶT CHỮ GỢI Ý MỜ (PLACEHOLDER) ---
        SetPlaceholderText(regUsername, "Username");
        SetPlaceholderText(regPassword, "Password");
        SetPlaceholderText(regEmail, "Email");
        SetPlaceholderText(regCharName, "Character Name");
        SetPlaceholderText(regPhone, "Mobile Phone");

        SetPlaceholderText(loginUsername, "Username");
        SetPlaceholderText(loginPassword, "Password");

        // --- 3. CÀI ĐẶT ẨN MẬT KHẨU (DẤU *) ---
        if (regPassword != null)
        {
            regPassword.contentType = TMP_InputField.ContentType.Password;
            regPassword.ForceLabelUpdate();
        }
        if (loginPassword != null)
        {
            loginPassword.contentType = TMP_InputField.ContentType.Password;
            loginPassword.ForceLabelUpdate();
        }

        // Khởi tạo màn hình ban đầu
        ShowLoginPanel();
    }

    private void SetPlaceholderText(TMP_InputField inputField, string textToSet)
    {
        if (inputField != null && inputField.placeholder != null)
        {
            TextMeshProUGUI placeholderComponent = inputField.placeholder.GetComponent<TextMeshProUGUI>();
            if (placeholderComponent != null)
            {
                placeholderComponent.text = textToSet;
            }
        }
    }

    #region Chuyển đổi màn hình
    public void ShowRegisterPanel()
    {
        registerPanel.SetActive(true);
        loginPanel.SetActive(false);
        successPanel.SetActive(false);
        ClearRegisterInputs();
    }

    public void ShowLoginPanel()
    {
        registerPanel.SetActive(false);
        loginPanel.SetActive(true);
        successPanel.SetActive(false);
        ClearLoginInputs();
    }

    public void CloseSuccessPanel()
    {
        successPanel.SetActive(false);
    }
    #endregion

    #region Xử lý Đăng Ký
    public void OnRegisterClick()
    {
        regErrorText.text = "";

        string username = regUsername.text.Trim();
        string password = regPassword.text;
        string email = regEmail.text.Trim();
        string charName = regCharName.text.Trim();
        string phone = regPhone.text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(email) || string.IsNullOrEmpty(charName) || string.IsNullOrEmpty(phone))
        {
            regErrorText.text = "Vui lòng nhập đầy đủ thông tin!";
            return;
        }

        if (!Regex.IsMatch(username, @"^[a-z0-9]{1,20}$"))
        {
            regErrorText.text = "Username chỉ gồm chữ viết thường, số và không quá 20 ký tự!";
            return;
        }

        if (password.Length < 6 || password.Length > 20 || !Regex.IsMatch(password, @"(?=.*[@#$%])"))
        {
            regErrorText.text = "Password dài 6-20 ký tự và chứa ít nhất 1 ký tự đặc biệt (@#$%)!";
            return;
        }

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            regErrorText.text = "Định dạng Email không hợp lệ!";
            return;
        }

        if (charName.Length > 15)
        {
            regErrorText.text = "Character name không được dài quá 15 ký tự!";
            return;
        }

        if (!Regex.IsMatch(phone, @"^(03|05|07|08|09)\d{8}$"))
        {
            regErrorText.text = "Số điện thoại di động Việt Nam không hợp lệ!";
            return;
        }

        if (IsUsernameExist(username))
        {
            regErrorText.text = "Tài khoản này đã tồn tại!";
            return;
        }

        SaveAccountToFile(username, password, email, charName, phone);
        ShowLoginPanel();
    }

    private void SaveAccountToFile(string user, string pass, string email, string charName, string phone)
    {
        string accountData = $"{user}\t{pass}\t{email}\t{charName}\t{phone}";
        using (StreamWriter sw = new StreamWriter(filePath, true))
        {
            sw.WriteLine(accountData);
        }
    }

    private bool IsUsernameExist(string username)
    {
        if (!File.Exists(filePath)) return false;

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            string[] data = line.Split('\t');
            if (data.Length > 0 && data[0].Equals(username, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
    #endregion

    #region Xử lý Đăng Nhập
    public void OnLoginClick()
    {
        loginErrorText.text = "";
        string user = loginUsername.text.Trim();
        string pass = loginPassword.text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            loginErrorText.text = "Vui lòng nhập đầy đủ Username và Password!";
            return;
        }

        if (!File.Exists(filePath))
        {
            loginErrorText.text = "Tài khoản hoặc mật khẩu không chính xác! (File dữ liệu trống)";
            return;
        }

        string[] lines = File.ReadAllLines(filePath);
        bool isSuccess = false;

        foreach (string line in lines)
        {
            string[] data = line.Split('\t');

            if (data.Length >= 5)
            {
                string fileUser = data[0];
                string filePass = data[1];

                if (fileUser == user && filePass == pass)
                {
                    isSuccess = true;

                    // Chuyển thẳng sang Scene chơi game.
                    // Đảm bảo "GameScene" là tên chính xác của Scene bạn muốn tải.
                    SceneManager.LoadScene("Level1");

                    break;
                }
            }
        }

        if (!isSuccess)
        {
            loginErrorText.text = "Tài khoản hoặc mật khẩu không chính xác!";
        }
    }

    // Hàm này giữ lại để an toàn, tránh lỗi giao diện nếu nút bấm cũ vẫn còn liên kết
    private void DisplaySuccessPanel(string[] accountData)
    {
        successPanel.SetActive(true);
        successInfoText.text = $"<b>ĐĂNG NHẬP THÀNH CÔNG!</b>\n\n" +
                               $"<b>Username:</b> {accountData[0]}\n" +
                               $"<b>Email:</b> {accountData[2]}\n" +
                               $"<b>Character Name:</b> {accountData[3]}\n" +
                               $"<b>Phone:</b> {accountData[4]}";
    }
    #endregion

    #region Helper dọn dẹp Input
    private void ClearRegisterInputs()
    {
        regUsername.text = "";
        regPassword.text = "";
        regEmail.text = "";
        regCharName.text = "";
        regPhone.text = "";
        regErrorText.text = "";
    }

    private void ClearLoginInputs()
    {
        loginUsername.text = "";
        loginPassword.text = "";
        loginErrorText.text = "";
    }
    #endregion
}