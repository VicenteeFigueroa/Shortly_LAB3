# AI Prompts Used

The following AI prompts were used during the development of this REST API and Content Negotiation feature:

1. "generame el codigo de un controlador de urls que tenga un get global y por id, un post y un delete, siguiendo la estructura de API REST y usando el ILinkService"
   *(Prompt para crear UrlsController.cs y sus endpoints principales)*

2. "generame el codigo de un controlador de stats, que tenga un get en donde devuelva el total de links y clicks"
   *(Prompt para crear StatsController.cs)*

3. "actualiza ILinkRepository y LinkRepository para agregar el metodo DeleteAsync que necesita el controlador"
   *(Prompt para implementar el borrado de links en capa de base de datos)*

4. "modifica el Program.cs para que los controladores soporten Content Negotiation leyendo el header Accept"
   *(Prompt para añadir la configuración de AddControllers y AddXmlSerializerFormatters)*

5. "creame los DTOs StatsResponse y CreateUrlRequest en la carpeta Application/DTOs que necesiten los endpoints"
   *(Prompt para crear los modelos de entrada y salida usados en los controladores)*
