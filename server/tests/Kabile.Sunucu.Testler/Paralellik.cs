// Entegrasyon testleri (iki işçi, işçi başına 5 bağlantı, fikstür başına havuz) aynı PostgreSQL'i paylaşır
// (max_connections=100); çok sınıf aynı anda koşunca "too many clients" ile düşüyordu. Eşzamanlı sınıf sayısı sınırlanır.
[assembly: CollectionBehavior(MaxParallelThreads = 2)]
