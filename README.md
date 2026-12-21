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
| bolum-3 | S şeklinde yol, iki devriye görevlisi, kovalayan görevli dalgaları, ıslak kısayollar, süre ve skor, bitiş ekranı |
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
| W11 | NavMesh, kovalayan görevli (devriye ve kovalama), 3 dalga, bölümlere göre artan zorluk |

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

## W11: Düşmanlar ve dalgalar

### Zorluk eğrisi (bölüm bölüm)
Bölümler ilerledikçe kameralar azalır, kovalayan görevliler artar ve hızlanır.

| Bölüm | Kamera | Devriye görevlisi | Kovalayan görevli |
|---|---|---|---|
| bolum-1 | 4 | 1 | yok |
| bolum-2 | 3 | 1 | 1 tane, yavaş (2.2 m/s), kısa görüş (5 m) |
| bolum-3 | 2 | 2 | 3 dalga: 10. sn'de 1, 35. sn'de 2, 60. sn'de 2 görevli, hızları 3.2, 3.8, 4.4 m/s, görüş 8 m |

Hırsız 6 m/s koşar, bu yüzden en hızlı görevliden bile kaçılabilir.

### Enemy rules (düşman kuralları)
- **Ne istiyor:** Sadece **eser taşıyan** hırsızı kovalar. Eliniz boşsa sizi kovalamaz ("eser taşıyorsan avlanırsın, eli boşsan güvendesin").
- **Ne zaman kovalar:** Sizi eser taşırken **görüş menzilinin** (8 m, bolum-2'de 5 m) içinde görürse.
- **Ne zaman vazgeçer:** Aranız **bırakma menzilinden** (12 m, bolum-2'de 8 m) açılırsa ya da eseri bırakırsanız / teslim ederseniz. İki menzil olmasının sebebi görevlinin sürekli kovala-bırak arasında titrememesi.
- **Dokunursa:** Eser kafanızdan düşer (kameranın yakalamasıyla aynı etki).
- **Devriye:** Kovalamadığı zaman 4 devriye noktasından birini rastgele seçip oraya yürür.
- **Dalgalar:** Bolum-3'te 3 kapıdan dalgalar gelir. Ekranın üstünde "Dalga 1/3" yazar ve uyarı sesi çalar.

### Difficulty notes (üç tur testinden sonra doldurulacak)
Her tur 120 sn, teslim sayıları süreyi 3 parçaya bölerek yazılacak:

| Tur | 0:00-0:40 | 0:40-1:20 | 1:20-2:00 | Not |
|---|---|---|---|---|
| 1 | _yazılacak_ | _yazılacak_ | _yazılacak_ | |
| 2 | _yazılacak_ | _yazılacak_ | _yazılacak_ | |
| 3 | _yazılacak_ | _yazılacak_ | _yazılacak_ | |

Değerlendirme: son bölümde ilk bölümle aynı sayıda teslim varsa eğri düz (dalgaları güçlendir). Son bölümde hiç teslim yoksa duvar (son dalgayı küçült/yavaşlat). Turlar arası toplam artıyorsa eğri doğru. Neyi değiştirdiğimiz: _yazılacak_

## Yapay zeka kullanımı
Derste yapay zeka kullanımının belirtilmesi gerektiği için not düşüyoruz: proje boyunca bazı bölümlerde (kod açıklama, hata ayıklama, çalışma notları, bazı kod parçaları) Claude (Anthropic) yardımcı olarak kullanıldı. Hangi kodların nasıl çalıştığını ekip olarak açıklayabiliriz.

## Kaynaklar ve krediler
- Ses dosyaları (`Assets/Audio`): ders için hazırlanan W10 ses paketi. Dosyalar sıfırdan sentezlenmiştir, ders projelerinde serbestçe kullanılabilir (bkz. `Assets/Audio/README.txt`).
- Ders slaytları ve örnek proje: Dr. Mehmet Kurucan, CIF417 Game Design and Development.
- Unity paketleri: Cinemachine, Input System, TextMeshPro, Universal Render Pipeline.

## Ekip
GitHub kullanıcıları: bmertoncu (Burak Mert), direncpola, gozukucuksude, eylulazarr, N. Barbaros.
