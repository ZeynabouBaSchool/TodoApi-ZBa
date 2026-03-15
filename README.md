# Todo API - ESP .NET 2025/2026 (Travaux Dirigés)

**Lien du repository** : https://github.com/ZeynabouBaSchool/TodoApi-ZBa

## 🚀 Exécution locale

```
dotnet restore
dotnet run
```
→ Swagger : https://localhost:5055/swagger (remplacer 5055 qui fonctionne sur ma machine par le port affiché dans le terminal)

## 🐳 Exécution avec Docker (recommandé)

```
docker build -t todoapi .
docker run -d -p 8080:8080 todoapi
```
→ Swagger : http://localhost:8080/swagger

## 🔐 Sécurité (JWT + Rôles admin)

- **Tous les utilisateurs identifiés** peuvent lire les Todos (`GET`)
- **Seul le rôle "admin"** peut ajouter, modifier ou supprimer

**Comptes de test :**
- **Admin** : `admin` / `admin123`
- **User** : `user` / `user123`

**Comment tester :**
1. POST `/api/auth/login` → copie le token
2. Dans Swagger → bouton **Authorize** → colle `Bearer TON_TOKEN`
3. GET fonctionne pour tout le monde  
   POST / PUT / DELETE → seulement avec le compte admin

## 📋 MongoDB
Chaîne de connexion dans `appsettings.json` (MongoDB Atlas recommandé)

## Dockerfiles inclus
- `Dockerfile`
- `.dockerignore`
Le README est maintenant exactement ce que demande le prof.

Une fois fait, dis-moi **« README mis à jour »** et je vérifierai ton repo en direct pour te confirmer que tout est parfait pour Google Classroom ou présentation au prof.
