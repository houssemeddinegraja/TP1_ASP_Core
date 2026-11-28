# TP1 — ASP.NET Core MVC et systèmes de routage

## Réponses

### 1.

Voir l'action `ByRelease` dans `MovieController.cs` (routage par attribut) et la route `byRelease`, commentée, dans `Program.cs` (routage conventionnel).

### 2.

Avec `/Movie/released/2020`, on obtient une erreur **404** : la route attend deux segments (année et mois), donc aucune route ne correspond à l'URL.

Pour rendre `month` optionnel, on ajoute `?` dans la route (`{month?}`) et on déclare le paramètre en `int? month` pour qu'il puisse valoir `null` quand le mois est absent.

### 3.

Quand une contrainte n'est pas respectée (ex. `/Movie/released/2020/13` ou `/Movie/released/20/03`), on obtient un **404** et non un 400 : les contraintes ne valident pas les données, elles déterminent seulement si la route correspond à l'URL.

### 4.

Il n'est pas nécessaire d'ajouter `app.MapControllers()` : `app.MapControllerRoute()` enregistre déjà les actions de tous les contrôleurs, y compris celles routées par attribut. `MapControllers()` n'est indispensable que si l'application n'utilise aucune route conventionnelle (cas typique d'une Web API).

- `MapControllerRoute()` : routage **conventionnel**, une règle globale définie dans `Program.cs`, l'URL découle du nom du contrôleur et de l'action.
- `MapControllers()` : routage **par attribut**, chaque contrôleur ou action définit sa propre route avec `[Route]`, `[HttpGet]`, etc.

**Avantages du routage par attribut :**
- **Lisibilité** : la route est écrite juste au-dessus de l'action concernée.
- **Granularité** : chaque action peut avoir une URL entièrement personnalisée.
- **Maintenance** : renommer une méthode ne change pas l'URL.
- **API** : il intègre les verbes HTTP, c'est le standard pour les API REST.

**Inconvénients du routage par attribut :**
- Les routes sont **dispersées** dans tous les contrôleurs au lieu d'être centralisées.
- C'est plus **verbeux** : chaque action doit avoir son attribut.
- Pour une application MVC classique avec vues, une règle conventionnelle unique suffit souvent.

### 5.

Voir `Models/Customer.cs`, `ViewModels/MovieCustomerViewModel.cs`, l'action `Customers` dans `MovieController.cs` et la vue `Views/Movie/Customers.cshtml` (URL : `/Movie/Customers`).

On ne peut pas utiliser `@model Movie` et `@model List<Customer>` dans la même vue, car une vue est **fortement typée** sur un **seul** modèle : elle n'accepte qu'une seule directive `@model`. De plus, le contrôleur ne transmet qu'**un seul objet** à la vue avec `return View(...)`.

Le **ViewModel** résout ce problème en regroupant dans **un seul objet** toutes les données dont la vue a besoin (ici le film et la liste de ses clients). La vue reçoit ainsi un modèle unique, et on évite de modifier les modèles du domaine (par exemple ajouter une liste de clients dans `Movie`) uniquement pour les besoins de l'affichage.