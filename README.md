# Müzedeki Hırsız (Carry & Deliver)

CIF417 Oyun Tasarımı ve Geliştirme dersi grup projesi. Unity 6 (6000.3.25f1, URP) ile yapıldı.

Müzeye giren bir hırsızı yönetiyoruz: sanat eserlerini alıp çıkış kapısına götürmemiz gerekiyor.
Yolda güvenlik kameraları, devriye gezen güvenlik görevlileri ve kaygan ıslak zeminler var.
Kameranın görüş alanına eser taşırken girersek eser kafamızdan düşer.

## Nasıl çalıştırılır
1. Unity Hub ile projeyi aç (Unity 6000.3.25f1).
2. `Assets/_Project/Scenes/bolum-1` sahnesini aç ve Play'e bas.
3. Sırasıyla `bolum-1`, `bolum-2`, `bolum-3` oynanır. Bölümler çıkış kapısından geçilince birbirine bağlanır.
4. `main` sahnesi dersteki örnek (Cube Courier) alanıdır.

## Kontroller
| Tuş | İş |
|---|---|
| W A S D / oklar | Hareket |
| Space | Zıpla |
| E | Taşıdığın eseri bırak |

Ağır eser taşırken (hırsız 1 + eser ağırlığı toplamı 4 ve üstü) zıplama alçalır.

## Bölümler
| Sahne | İçerik |
|---|---|
| bolum-1 | Eser toplama, güvenlik kameraları, dolaşan güvenlik görevlisi |
| bolum-2 | Koni (3D) kameralar, kaygan ıslak zemin, ağırlıklı zıplama |
| bolum-3 | S şeklinde yol, iki güvenlik görevlisi, ıslak kısayollar, süre ve skor, bitiş ekranı |
| main | Ders örneği alanı (Cube Courier) |

## Haftalara göre yapılanlar
| Hafta | Yapılan |
|---|---|
| W01-W03 | Sahne kurulumu, nesneler, Detect → Who? → Act kalıbı (tetikleyiciler) |
| W04 | Eser alıp bırakma (E), hızlanma, kaygan zemin, dolaşan görevli |
| W05-W06 | Takip kamerası, kamera titreşimi, kamera bölgesi, kargo pad'leri, hafif/ağır kargo |
| W07 | HUD (skor ve süre), tur sayacı, bitiş ekranı, Play again, en iyi skor |
| W08 | Telafi dersi: UI paketi (`UI_added`), W09 commit'inde işlendi |
| W09 | Karakter animasyonları (bekle, yürü, zıpla, irkil), bölüm 3 |
| W10 | Arka plan müziği, ses efektleri, teslim kutlaması (altın parçacık ve `+puan`), bitiş sesi, Audio Mixer ve ses ayarları |

## W10: Ses ve geri bildirim
- **Ses efektleri:** eser alma, bırakma, teslim, yakalanma (kameraya girme), zıplama, bitiş
- **Müzik:** döngülü arka plan müziği, bölümler arasında kesilmeden devam eder
- **Teslim kutlaması:** kapıda altın parçacık patlaması ve yükselen `+puan` yazısı
- **Audio Mixer (`GameMixer`):** `Music` ve `SFX` grupları
- **Ses ayarı:** bitiş ekranında iki slider (Müzik ve Efekt). Seçilen değer `PlayerPrefs` ile kaydedilir, oyun yeniden açılınca hatırlanır

### Geri bildirim notları (testlerden sonra doldurulacak)
**Gözler kapalı testi** (sadece sese bakarak oynamak):
- Eser alma, teslim ve yakalanma sesleri ayırt ediliyor mu? _(test sonucu yazılacak)_

**Sessiz test** (sesi kapatıp oynamak):
- Sadece görüntüden ne olduğu anlaşılıyor mu? _(test sonucu yazılacak)_

## Yapay zeka kullanımı
Derste yapay zeka kullanımının belirtilmesi gerektiği için not düşüyoruz: proje boyunca bazı bölümlerde (kod açıklama, hata ayıklama, çalışma notları, bazı kod parçaları) Claude (Anthropic) yardımcı olarak kullanıldı. Hangi kodların nasıl çalıştığını ekip olarak açıklayabiliriz.

## Kaynaklar ve krediler
- Ses dosyaları (`Assets/Audio`): ders için hazırlanan W10 ses paketi. Dosyalar sıfırdan sentezlenmiştir, ders projelerinde serbestçe kullanılabilir (bkz. `Assets/Audio/README.txt`).
- Ders slaytları ve örnek proje: Dr. Mehmet Kurucan, CIF417 Game Design and Development.
- Unity paketleri: Cinemachine, Input System, TextMeshPro, Universal Render Pipeline.

## Ekip
GitHub kullanıcıları: bmertoncu (Burak Mert), direncpola, gozukucuksude, eylulazarr, N. Barbaros.
