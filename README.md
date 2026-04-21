# At Yarışı Oyunu (C#)

Bu projede basit bir at yarışı oyunu yaptım. Windows Forms kullanarak geliştirdim. Amaç, atların rastgele ilerlediği küçük bir yarış simülasyonu oluşturmak.

## Proje Mantığı

3 tane at var (PictureBox). Timer çalıştıkça bu atlar sağa doğru rastgele ilerliyor. İlk bitiş çizgisine ulaşan at yarışı kazanıyor.

Aynı zamanda:

* Yarış süresi tutuluyor
* O an önde olan at ekranda gösteriliyor
* Yarış bitince kazanan yazıyor

## Nasıl Kullanılır?

* Başlat butonuna basınca yarış başlar
* Atlar rastgele ilerler
* Kazanan belli olunca yarış durur
* Reset butonuyla tekrar başlatabilirsin

## Kullandığım Yapılar

* Timer (hareket için)
* Random (rastgele hız için)
* PictureBox (atlar)
* Label (bilgiler)

## Not

Bu projeyi pratik yapmak için yaptım. Daha geliştirilebilir.
