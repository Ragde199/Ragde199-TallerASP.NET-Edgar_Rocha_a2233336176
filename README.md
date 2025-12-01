# ?? Taller ASP.NET Core - Gestor de Tareas

**Autor:** Edgar Rocha  
**Matrícula:** a2233336176  
**Curso:** Uso de ASP.NET Core

---

## ?? Descripción del Proyecto

Aplicación web de gestión de tareas desarrollada con **ASP.NET Core 8** y patrón **MVC (Modelo-Vista-Controlador)**. 

Este proyecto fue desarrollado como parte del seguimiento al webinar "Uso de ASP.NET Core" y permite a los usuarios crear, gestionar y organizar sus tareas personales de manera eficiente.

---

## ? Características Principales

### ?? Autenticación de Usuarios
- Sistema de registro e inicio de sesión con **ASP.NET Core Identity**
- Cada usuario tiene su **lista de tareas personalizada**
- Protección de rutas con `[Authorize]`

### ?? Funcionalidades CRUD Completas
- ? **Crear** nuevas tareas
- ?? **Leer** y visualizar tareas
- ?? **Actualizar** tareas existentes
- ??? **Eliminar** tareas

### ?? Características Adicionales
- **Filtrado por prioridad u orden**: Organiza tus tareas según tus necesidades
- **Búsqueda en tiempo real**: Filtra por título o descripción
- **Marcar tareas como completadas**: Sistema de checkbox interactivo
- **Adjuntar imágenes**: Soporte para agregar contexto visual a las tareas
- **Drag & Drop**: Reordena tareas arrastrando y soltando
- **Interfaz responsiva**: Diseñada con Bootstrap 5

---

## ??? Tecnologías Utilizadas

| Tecnología | Versión | Propósito |
|-----------|---------|-----------|
| **ASP.NET Core** | 8.0 | Framework web principal |
| **C#** | 12.0 | Lenguaje de programación |
| **Entity Framework Core** | 8.0 | ORM para acceso a datos |
| **SQLite** | - | Base de datos |
| **Bootstrap** | 5.3 | Framework CSS |
| **jQuery** | 3.7 | Manipulación del DOM |
| **Sortable.js** | 1.15 | Drag & Drop |
| **Bootstrap Icons** | 1.11 | Iconografía |

---

## ?? Estructura del Proyecto

```
Taller ASP.NET Web/
?
??? Controllers/
?   ??? HomeController.cs          # Página de inicio
?   ??? TasksController.cs         # CRUD de tareas
?
??? Models/
?   ??? TaskItem.cs                # Modelo de tarea
?
??? Views/
?   ??? Home/
?   ?   ??? Index.cshtml           # Vista principal
?   ??? Tasks/
?   ?   ??? Index.cshtml           # Lista de tareas
?   ?   ??? Create.cshtml          # Crear tarea
?   ?   ??? Edit.cshtml            # Editar tarea
?   ?   ??? _TaskCard.cshtml       # Componente de tarjeta
?   ?   ??? _TaskDetail.cshtml     # Vista detalle
?   ??? Shared/
?       ??? _Layout.cshtml         # Layout principal
?
??? Data/
?   ??? ApplicationDbContext.cs    # Contexto de EF Core
?   ??? Migrations/                # Migraciones de BD
?
??? wwwroot/
?   ??? css/
?   ?   ??? site.css               # Estilos personalizados
?   ??? js/
?       ??? task.js                # JavaScript de tareas
?
??? Program.cs                     # Configuración de la app
```

---

## ?? Instalación y Configuración

### Requisitos Previos
- **.NET 8 SDK** o superior
- **Visual Studio 2022** o **Visual Studio Code**
- **Git**

### Pasos de Instalación

1. **Clonar el repositorio**
```bash
git clone https://github.com/Ragde199/TallerApis-Rest-Edgar_Rocha_a2233336176.git
cd TallerApis-Rest-Edgar_Rocha_a2233336176
```

2. **Navegar a la carpeta del proyecto**
```bash
cd "Taller ASP.NET Web"
```

3. **Restaurar dependencias**
```bash
dotnet restore
```

4. **Aplicar migraciones de base de datos**
```bash
dotnet ef database update
```

5. **Ejecutar la aplicación**
```bash
dotnet run
```

6. **Abrir en el navegador**
```
https://localhost:7016
```

---

## ?? Modelo de Datos

### TaskItem (Tarea)

```csharp
public class TaskItem
{
    public int id { get; set; }                    // ID único
    public string Title { get; set; }               // Título (requerido)
    public string? Description { get; set; }        // Descripción (opcional)
    public bool IsCompleted { get; set; }           // Estado de completado
    public int Order { get; set; }                  // Orden para drag & drop
    public byte[]? Image { get; set; }              // Imagen adjunta
    public string? ImageContentType { get; set; }   // Tipo MIME de imagen
    public DateTime CreatedAt { get; set; }         // Fecha de creación
    public string UserId { get; set; }              // ID del usuario propietario
}
```

---

## ?? Capturas de Pantalla

### Página Principal
- Banner de bienvenida
- Descripción de características
- Tecnologías utilizadas

### Lista de Tareas
- Vista de tarjetas con información resumida
- Checkboxes para marcar como completadas
- Iconos para indicar imágenes adjuntas
- Drag handles para reordenar

### Crear/Editar Tarea
- Formulario con validaciones
- Carga de imágenes
- Vista previa de imagen

---

## ?? Seguridad

- ? Autenticación con ASP.NET Core Identity
- ? Tokens Anti-Forgery en formularios
- ? Autorización por usuario (cada usuario solo ve sus tareas)
- ? Validación de modelos en servidor
- ? Logs de intentos de acceso no autorizados

---

## ?? Funcionalidades Detalladas

### CRUD Completo

#### **Crear (Create)**
- Formulario con validaciones
- Carga de imagen opcional
- Vista previa de imagen antes de guardar

#### **Leer (Read)**
- Lista paginada de tareas
- Vista detallada con toda la información
- Filtros por estado (todas, pendientes, completadas)
- Búsqueda por título o descripción

#### **Actualizar (Update)**
- Edición de título y descripción
- Reemplazo de imagen
- Bloqueo de edición en tareas completadas
- Cambio de orden mediante drag & drop

#### **Eliminar (Delete)**
- Confirmación antes de eliminar
- Eliminación en cascada (incluye imagen)

### Filtrado y Búsqueda
- Búsqueda en tiempo real
- Filtros: Todas, Pendientes, Completadas
- Ordenamiento personalizado

---

## ?? Endpoints Principales

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/` | Página de inicio |
| GET | `/Tasks` | Lista de tareas |
| GET | `/Tasks/Create` | Formulario de creación |
| POST | `/Tasks/Create` | Guardar nueva tarea |
| GET | `/Tasks/Edit/{id}` | Formulario de edición |
| POST | `/Tasks/Edit/{id}` | Actualizar tarea |
| POST | `/Tasks/DeleteConfirmed/{id}` | Eliminar tarea |
| POST | `/Tasks/ToggleComplete/{id}` | Cambiar estado |
| POST | `/Tasks/UpdateOrder` | Actualizar orden |
| GET | `/Tasks/GetTaskDetail/{id}` | Detalle de tarea (AJAX) |

---

## ?? Casos de Uso

1. **Usuario nuevo**
   - Se registra en la aplicación
   - Crea su primera tarea
   - Adjunta una imagen de referencia

2. **Usuario existente**
   - Inicia sesión
   - Ve su lista de tareas personalizadas
   - Filtra por tareas pendientes
   - Reordena sus tareas por prioridad
   - Marca tareas como completadas

3. **Gestión de tareas**
   - Busca una tarea específica
   - Edita la descripción
   - Elimina tareas completadas antiguas

---

## ?? Aprendizajes Clave

Durante el desarrollo de este proyecto se aplicaron los siguientes conceptos:

- ? Patrón **MVC (Modelo-Vista-Controlador)**
- ? **Entity Framework Core** y migraciones
- ? **Autenticación y autorización** con Identity
- ? **Razor Pages** y sintaxis Razor
- ? **AJAX** para cargas dinámicas
- ? **Validaciones** del lado del cliente y servidor
- ? **Responsive Design** con Bootstrap
- ? **Manejo de imágenes** (upload, almacenamiento, visualización)

---

## ?? Problemas Conocidos

- Las tareas completadas no pueden editarse (es un comportamiento intencional)
- El tamaño máximo de imagen está limitado por la configuración del servidor

---

## ?? Mejoras Futuras

- [ ] Añadir categorías o etiquetas
- [ ] Implementar fechas de vencimiento
- [ ] Notificaciones de tareas próximas a vencer
- [ ] Exportar tareas a PDF o Excel
- [ ] Modo oscuro
- [ ] Compartir tareas con otros usuarios
- [ ] API REST para integración con apps móviles

---

## ????? Autor

**Edgar Rocha**  
Matrícula: a2233336176  
[GitHub](https://github.com/Ragde199)

---

## ?? Licencia

Este proyecto fue desarrollado con fines educativos como parte del curso "Uso de ASP.NET Core".

---

## ?? Agradecimientos

- Al instructor del webinar "Uso de ASP.NET Core"
- A la comunidad de ASP.NET Core por su documentación
- A Microsoft por el framework ASP.NET Core

---

**Fecha de entrega:** Noviembre 2024  
**Versión:** 1.0
