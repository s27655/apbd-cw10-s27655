
## Odpowiedzi na pytania

### Dlaczego nie wolno przechowywać haseł w postaci jawnej?

Gdyby baza danych wyciekła, atakujący natychmiast zna hasła wszystkich użytkowników — często tych samych, których używają w innych serwisach. Hashowanie sprawia, że nawet po przejęciu bazy odzyskanie hasła jest kosztowne obliczeniowo.

### Dlaczego sam SHA-256 nie jest dobrym wyborem do haseł?

SHA-256 to szybka funkcja skrótu ogólnego przeznaczenia — GPU wykonuje miliardy operacji na sekundę. Atakujący może przeszukać ogromne słowniki w sekundy. Algorytmy takie jak bcrypt są celowo wolne (koszt obliczeniowy jest regulowany), co sprawia, że brute-force jest niepraktyczny.

### Po co używa się soli?

Sól to losowy ciąg dołączany do hasła przed hashowaniem. Dzięki temu dwa identyczne hasła dają różne skróty — uniemożliwia to ataki tęczowymi tablicami i ujawnienie, że dwie osoby mają to samo hasło.

### Czym różni się sól od pieprzu?

| Sól | Pieprz |
|-----|--------|
| Unikalna dla każdego hasła | Jeden wspólny sekret dla całej aplikacji |
| Przechowywana w bazie razem ze skrótem | Przechowywany **poza** bazą (zmienna środowiskowa, user secrets) |
| Chroni przed atakami tęczowymi tablicami | Dodaje warstwę ochrony — nawet przy wycieku bazy atakujący potrzebuje pieprzu |

### Czym różni się uwierzytelnienie od autoryzacji?

- **Uwierzytelnienie** (*authentication*) — potwierdzenie tożsamości: „kto to jest?" (login + hasło → sesja).
- **Autoryzacja** (*authorization*) — sprawdzenie uprawnień: „czy ta osoba może to zrobić?" (rola Admin → dostęp do `/Admin`).

W tej aplikacji: `UseAuthentication` odczytuje cookie i ustala tożsamość; `[Authorize]` / `[Authorize(Roles="Admin")]` sprawdza uprawnienia.

### Dlaczego ukrycie linku w widoku nie wystarcza jako zabezpieczenie?

Widok renderuje HTML — każdy może samodzielnie wpisać URL w przeglądarce lub użyć narzędzi jak `curl`. Autoryzacja musi być egzekwowana na serwerze (atrybut `[Authorize]` na akcji kontrolera), a nie po stronie klienta.

### Dlaczego komunikat „nie ma takiego użytkownika" przy logowaniu może być problemem?

Ujawnia informację o tym, który z dwóch elementów (email lub hasło) jest błędny. Atakujący może użyć tego do enumeracji kont — sprawdzić, które adresy email są zarejestrowane. Bezpieczny komunikat to zawsze ogólne: *„Nieprawidłowe dane logowania."*


