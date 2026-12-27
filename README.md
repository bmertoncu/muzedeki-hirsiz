# Müzedeki Hırsız (Carry & Deliver)

CIF417 Oyun Tasarımı ve Geliştirme dersi grup projesi. Unity 6 (6000.3.25f1, URP) ile yapıldı.

Müzeye giren bir hırsızı yönetiyoruz: sanat eserlerini alıp çıkış kapısına götürmemiz gerekiyor.
Yolda güvenlik kameraları, devriye gezen güvenlik görevlileri ve kaygan ıslak zeminler var.
Kameranın görüş alanına eser taşırken girersek eser kafamızdan düşer.

**Tür:** A (Carry & Deliver).

**Ana döngü:** Eseri bul, üstüne yürüyüp başının üstüne al, kameralara ve görevlilere yakalanmadan çıkış kapısına götür, teslim et, sıradaki esere dön. Ağır eser daha çok puan getirir ama zıplamayı alçaltır.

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
| Esc | Duraklat (bolum-3) |
| R | Süre bitince tekrar oyna (bolum-1, bolum-2) |

`bolum-1` ve `bolum-2`'de süre bitince teslim edilen eser sayısını ve o bölümün en iyi sonucunu gösteren bitiş ekranı açılır.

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
| W04 | Eser alıp bırakma (E), hızlanma, zıplama (`PlayerJump`), kaygan zemin, dolaşan görevli |
| W05-W06 | Takip kamerası, kamera titreşimi, kamera bölgesi, kargo pad'leri, hafif/ağır kargo |
| W07 | HUD (skor ve süre), tur sayacı, bitiş ekranı, Play again, en iyi skor |
| W08 | Telafi dersi: UI paketi (`UI_added`), W09 commit'inde işlendi |
| W09 | Karakter animasyonları (bekle, yürü, zıpla, irkil), bölüm 3 |
| W10 | Arka plan müziği, ses efektleri, teslim kutlaması (altın parçacık ve `+puan`), bitiş sesi, Audio Mixer ve ses ayarları |
| W11 | NavMesh, kovalayan görevli (devriye ve kovalama), 3 dalga, bölümlere göre artan zorluk |

## W02: Fiiller (Verbs)
Oyundaki temel eylemler ve etkileştikleri unsurlar:

- **Taşı (Carry):**
  1. Sanat eserleri / kargo kutuları (üzerinden geçince başın üstündeki `CarryPoint`'e alınır).
  2. Ağırlık farkı (ağır eser taşırken zıplama alçalır; `main` sahnesinde kuryenin `Rigidbody.mass` değeri artar).
  3. Çıkış kapısı / teslim bölgesi (eseri elden teslim edip puan/ilerleme kazandırır).
- **Bırak (Drop — E):**
  1. Kovalayan güvenlik görevlileri (eseri yere bırakınca görevli kovalamayı bırakır).
  2. Güvenlik kameraları (görüş konisine eserle yakalanmadan önce stratejik bırakma yapılabilir).
  3. Tekrar alma gecikmesi (`0.5–0.6 sn` bekleme süresi sayesinde bırakılan eser anında geri yapışmaz).
- **Zıpla (Jump — Space):**
  1. Zemin ve platformlar (`Ground` katmanı üzerinde `Raycast` veya `CharacterController.isGrounded` kontrolü).
  2. Kaygan ıslak zemin / buz şeritleri (üzerinden atlayarak kontrol kaybını azaltma).
  3. Ağır eser kısıtı (ağır eser taşırken zıplama yüksekliği belirgin biçimde düşer).
- **Kaçın (Avoid):**
  1. Tarayan güvenlik kameraları (`Sweeper` + `VisionCone` + `SecurityZone`).
  2. Devriye gezen ve kovalayan güvenlik görevlileri (`Patroller`, `Enemy`).
  3. Kaygan zeminler (`WetFloor`, `Slippery`).

## W04-W05: Hissiyat Notları (Feel Notes)
### Hareket ve zıplama sayıları
- **Hareket hızı (`moveSpeed = 6`, bolum-1'de 6.5 / `main` sahnesinde `maxSpeed = 5`):** Haritayı sıkmadan geçecek kadar hızlı, ancak kamera konilerinin ve devriye görevlilerinin zamanlamasını okumaya izin verecek kadar kontrollü.
- **İvmelenme (`acceleration = 12` / `40`):** Hızlı tepki verir ama yön değiştirirken küçük bir akışkanlık bırakır; kaygan zeminde `grip` çarpanı ile belirgin şekilde yumuşar.
- **Dönüş hızı (`rotationSpeed = 14` / `turnSpeed = 720`):** Hırsız baktığı yönü anında belli eder, köşe dönüşlerinde gecikme hissettirmez.
- **Zıplama kuvveti (`jumpForce = 6.5`, ağır yükte `lowJumpForce`: bolum-1'de 1.5, bolum-2/3'te 2; `main` sahnesinde `PlayerJump.jumpForce = 5`):** Normalde net ve tok bir sıçrama verir; ağır eser taşırken zıplamayı kısıtlayarak rota seçimine anlam katar.
- **Kaygan zemin sürtünmesi (`WetFloor.grip = 0.3`, `Slippery.grip = 0.04`):** Islak zeminde savrulma hissi verir ama tamamen kontrolsüz değildir; buz şeridinde ise (`0.04`) giriş yönünü önceden planlamak gerekir.

### Kamera ayarları
- **Müze bölümleri (`bolum-1/2/3` — `CameraOcclusionController`):** Üstten açılı takip kamerası odayı ve güvenlik kameralarının tarama konilerini rahat okutur; hırsız duvar veya sütun arkasına geçtiğinde kamera açısı dinamik olarak değişerek karakteri görünür tutar.
- **Ders sahnesi (`main` — Cinemachine 3):** `CM_Follow` (mesafe `14`, eğim `40°`, damping `1, 1, 1`, dead zone `0.1 x 0.1`, lookahead `0.4 sn`) hareket yönünü önceden gösterir. Rampa bölgesine (`RampZone` / `CameraZone`) girildiğinde `CM_Ramp` (mesafe `16`, daha dik açı `60°`) devreye girer. Tehlikeye çarpınca `Hazard` üzerindeki `CinemachineImpulseSource` + `CM_Follow` üzerindeki `CinemachineImpulseListener` kısa bir kamera sarsıntısı üretir.

## W06: Denge Notları (Balance Notes)
- **Hafif vs. Ağır kargo (`CT_Light` / `CT_Heavy` ScriptableObject):** `CT_Light` (`1 puan`, `0 kg` ek ağırlık) hızlı ve güvenli puan getirir; `CT_Heavy` (`3 puan`, `+1 kg` ek ağırlık) daha riskli ama 3 kat değerlidir. `Cargo_Heavy` prefab varyantı turuncu renk, daha büyük ölçek ve daha ağır/yavaş sallanma (`Bobber`) ile görsel olarak ayrışır.
- **Yeniden doğma süresi (`CargoSpawner.delay = 4 sn`):** Aynı noktada bekleyip puan kasmayı engeller, oyuncuyu haritadaki diğer kargo noktalarına yönlendirir.
- **Müze ağırlık eşiği (`hirsizAgirligi 1 + eser agirlik >= 4`):** Turkuaz hafif eserlerde (`agirlik = 1`, toplam `2`) normal zıplama korunur; turuncu ağır eserlerde (`agirlik = 3`, toplam `4`) zıplama alçalır ve oyuncu ıslak zemin/kamera rotasında daha dikkatli olmak zorunda kalır.

**Test eden ne seçti:** _(test sonucu yazılacak)_

## W09: Animasyon Hissi Notları (Freeze-Frame Test)
- **Root + Visual ayrımı:** Fizik ve çarpışma kök objede (`Hirsiz_Karakter` / `Player`), animasyonlar ayak hizasındaki (`0, -1, 0`) `Visual` çocuğunda çalışır (`Apply Root Motion` kapalı).
- **Bekleme (`Courier_Idle`):** Hafif nefes alma (Scale `1.0 → 1.05 → 1.0`) — karakterin canlı ve komuta hazır olduğunu gösterir.
- **Yürüme (`Courier_Walk`):** Sağa-sola paytak sallanma (Rotation Z `+6° / -6°`, `Has Exit Time` kapalı, geçiş `0.1 sn`) — hareket yönü ve hızını uzaktan kamerada bile okunaklı kılar.
- **Zıplama (`Courier_Jump`):** Kalkışta uzama (`0.8 × 1.25`), inişte ezilme (`1.15 × 0.85`), döngüsüz (`Loop Time` kapalı) — zıplama anını net biçimde ayırır.
- **İrkilme (`Hirsiz_Irkilme`):** Kamera veya görevliye yakalanınca `Hit` tetikleyicisiyle oynar.
- **Bitiş ekranı (`GameOver_Show`):** `Canvas Group` Alpha + Scale animasyonu `Update Mode: Unscaled Time` ile çalıştığı için `Time.timeScale = 0` iken bile yumuşakça açılır.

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

## Ekip ve kim ne yaptı
| Üye (GitHub) | Yaptıkları (commit geçmişinden) |
|---|---|
| bmertoncu (Burak Mert) | Bölüm 1 ve 2 sahneleri, eser alma/bırakma, koni görüşlü güvenlik kameraları, bölüm geçişi, açı değiştiren kamera, animasyonların bölüm 1-2'ye eklenmesi, eser ses efektleri, görevlilerin duvar arkasını görmemesi, ders sahnesine `PlayerJump` ve ses/teslim efektleri, README notları |
| direncpola | Zıplama, ağırlıklı zıplama (bolum-2), arka plan müziği, nefes alma animasyonu, bitiş ekranında eser sayısı |
| gozukucuksude | Duvarlar ve lambalar, kılıç eseri, süre sayacı, eser sayacı, duraklatma menüsü |
| eylulazarr | Duvar, `Sweeper` güncellemesi, materyal düzenlemesi |
| N. Barbaros | Tetikleyiciler, hızlanma, E ile bırakma, devriye, takip kamerası, kargo pad'leri, HUD ve tur sayacı, karakter animasyonları, bolum-3, ses mixer'i ve teslim efekti, düşman ve dalgalar |
