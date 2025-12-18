# Evaluación - Proyecto Final Programación 1
## SCHIJMAN, VALENTINA - **APROBADO** (Nota Final: 8) - Promedio: 83.5/100

### Calificación Detallada

| Criterio | Puntos Obtenidos | Puntos Totales | Observaciones |
|----------|------------------|----------------|---------------|
| 1. Modelado y Diseño del Sistema | 19 | 22 | Ver detalles abajo |
| 2. ABM Completo | 20 | 27 | Ver detalles abajo |
| 3. Utilización de Archivos JSON en Memoria | 14 | 16 | Ver detalles abajo |
| 4. API REST y Controladores | 10 | 16 | Ver detalles abajo |
| 5. Validaciones y Manejo de Errores | 8 | 11 | Ver detalles abajo |
| 6. Estructura y Calidad del Código | 6 | 8 | Ver detalles abajo |
| **TOTAL PRÁCTICO** | **77** | **100** | |
| **NOTA TEÓRICA** | **90** | **100** | |
| **PROMEDIO FINAL** | **83.5** | **100** | Promedio de ambas notas |
| **NOTA FINAL** | **8** | **10** | Escala 1-10 |
| **ESTADO** | **APROBADO** | | Ambas partes aprobadas (>60) |

---

## Detalle por Criterio

### 1. Modelado y Diseño del Sistema (19/22)
- **Estructura de Clases y Entidades** (8/9): Clases bien definidas. Eliminación lógica presente (campo Eliminada). Tipos correctos.
- **Arquitectura en Capas** (11/13): Capas bien separadas. Mapeos implementados pero nombre incorrecto: MapearPeliculaRequestAResponse debería ser AEntity (línea 16).

### 2. ABM Completo (20/27)
- **Alta** (7/8): Valida duplicados correctamente (línea 64). Persiste en JSON. Validaciones de versiones presentes.
- **Baja** (6/6): Eliminación lógica correcta. Registra motivo y fecha.
- **Modificación** (5/6): Actualiza correctamente. Verifica existencia y películas eliminadas.
- **Consulta** (2/6): ERROR CRÍTICO: Falta método GET en controller para consultar película. Solo existe en Service pero no expuesto.

### 3. Utilización de Archivos JSON en Memoria (14/16)
- **Serialización** (8/9): Correctamente implementada con Formatting.Indented. Maneja archivo inexistente.
- **Gestión en Memoria** (6/7): Carga y actualiza correctamente. Rutas consistentes.

### 4. API REST y Controladores (10/16)
- **Endpoints** (4/9): Tiene POST, PUT, DELETE pero falta GET. DELETE usa [FromBody] string motivo (línea 45) cuando debería ser objeto Request.
- **Respuestas HTTP** (6/7): Usa códigos correctos. Manejo apropiado.

### 5. Validaciones y Manejo de Errores (8/11)
- **Validaciones** (6/7): Valida duplicados, versiones con enums. DataAnnotations presentes.
- **Manejo de Errores** (2/4): No hay try-catch para errores de archivos.

### 6. Estructura y Calidad del Código (6/8)
- **Organización** (3/4): Código organizado. Nombres descriptivos.
- **Buenas Prácticas** (3/4): Uso correcto de C#. Problema menor en nombres de métodos.

---

## Problemas Principales
1. Falta GET para consultar película por título o ID.
2. DELETE usa [FromBody] string cuando debería ser objeto Request.
3. Nombre de método incorrecto: MapearPeliculaRequestAResponse debería ser AEntity.

