using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    // --- Panel Utama ---
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject kreditPanel; // Tambahkan ini jika kamu punya panel kredit

    // --- Panel Konten di dalam Settings ---
    public GameObject soundSettingsPanel;
    public GameObject graphicsSettingsPanel;
    public GameObject gameplaySettingsPanel;

    void Start()
    {
        // Kondisi awal game, hanya menu utama yang tampil
        BukaMainMenu();
    }

    // --- FUNGSI NAVIGASI UTAMA ---

    public void BukaMainMenu()
    {
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        if (kreditPanel != null) kreditPanel.SetActive(false);
    }

    public void BukaPengaturan()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);

        // PENTING: Saat buka pengaturan, selalu reset ke kondisi awal
        // (sembunyikan semua panel konten)
        if (soundSettingsPanel != null) soundSettingsPanel.SetActive(false);
        if (graphicsSettingsPanel != null) graphicsSettingsPanel.SetActive(false);
        if (gameplaySettingsPanel != null) gameplaySettingsPanel.SetActive(false);
    }

    // --- FUNGSI UNTUK TAB DI DALAM PENGATURAN ---

    public void BukaSoundSettings()
    {
        // Nyalakan panel sound, dan pastikan yang lain mati
        if (soundSettingsPanel != null) soundSettingsPanel.SetActive(true);
        if (graphicsSettingsPanel != null) graphicsSettingsPanel.SetActive(false);
        if (gameplaySettingsPanel != null) gameplaySettingsPanel.SetActive(false);
    }

    public void BukaGameplaySettings()
    {
        // Nyalakan panel gameplay, dan pastikan yang lain mati
        if (soundSettingsPanel != null) soundSettingsPanel.SetActive(false);
        if (graphicsSettingsPanel != null) graphicsSettingsPanel.SetActive(false);
        if (gameplaySettingsPanel != null) gameplaySettingsPanel.SetActive(true);
    }

    // Nanti buat juga untuk BukaGraphicsSettings() dengan logika yang sama

    // --- FUNGSI UNTUK TOMBOL DI DALAM SUB-PANEL (Audio, Gameplay, dll) ---
    public void SimpanDanKembaliDariSubMenu()
    {
        // Fungsi ini untuk tombol "APPLY" dan "BACK" di dalam Audio/Gameplay settings
        // Cukup matikan panelnya saja untuk kembali ke pilihan tab
        if (soundSettingsPanel != null) soundSettingsPanel.SetActive(false);
        if (graphicsSettingsPanel != null) graphicsSettingsPanel.SetActive(false);
        if (gameplaySettingsPanel != null) gameplaySettingsPanel.SetActive(false);

        Debug.Log("Pengaturan disimpan (opsional) dan panel ditutup!");
    }


    // --- FUNGSI LAINNYA ---

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}