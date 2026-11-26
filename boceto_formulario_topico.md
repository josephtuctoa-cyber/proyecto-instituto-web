# Boceto – Formulario de Tópico (ISTP Argentina)

Un solo formulario (`index.aspx`) con 4 zonas: **Wizard** (registro), **Filtro**, **GridView**, **Repeater** y **DataList** (listados).

---

## Vista general de la página

```
+--------------------------------------------------------------+
|  ISTP ARGENTINA - Registro de atenciones en Tópico           |
|  [ Label de mensajes / errores ]                             |
|                                                              |
|  ZONA 1: WIZARD (registro de la atención)                    |
|  ZONA 2: FILTRO por DNI                                      |
|  ZONA 3: GRIDVIEW                                            |
|  ZONA 4: REPEATER                                            |
|  ZONA 5: DATALIST                                            |
+--------------------------------------------------------------+
```

---

## ZONA 1 – Wizard (3 pasos + final)

### Paso 1: Estudiante

```
+------------------------------------------------------------+
| 1. Estudiante  | 2. Atención | 3. Confirmar                |
|------------------------------------------------------------|
|  DNI:        [__________]  [Buscar]                        |
|  Nombres:    [______________________]                      |
|  Apellidos:  [______________________]                      |
|  Carrera:    [ -- Seleccione --           v ]              |
|  Ciclo:      [ -- Seleccione -- v ]                        |
|  Sección:    [ -- Seleccione -- v ]                        |
|                                                            |
|                                         [ Siguiente > ]    |
+------------------------------------------------------------+
```

| Campo | Control | Obligatorio | Datos / Regla | Columna BD |
|---|---|---|---|---|
| DNI | TextBox (máx. 8) | Sí | Solo 8 dígitos | `personas.dni` |
| Buscar | Button | – | Si el DNI existe, autocompleta los demás campos | – |
| Nombres | TextBox | Sí | – | `personas.nombres` |
| Apellidos | TextBox | Sí | – | `personas.apellidos` |
| Carrera | DropDownList | Sí | Computación e Informática, Administración, Contabilidad | `personas.id_carrera` |
| Ciclo | DropDownList | Sí | Primero, Segundo, Tercero, Cuarto, Quinto | `personas.id_ciclo` |
| Sección | DropDownList | Sí | A, B, C | `personas.id_seccion` |

### Paso 2: Atención

```
+------------------------------------------------------------+
| 1. Estudiante  | 2. Atención | 3. Confirmar                |
|------------------------------------------------------------|
|  Motivo:        [________________________________]         |
|  Medicamento:   [______________________]                   |
|  [ ] ¿Es alérgico?                                          |
|  Detalle alergia: [______________________]  (deshabilitado) |
|  Seguro de salud: [ Ninguno v ]                             |
|  Observación:   [                                  ]        |
|                 [                                  ]        |
|                                                            |
|                        [ < Anterior ]  [ Siguiente > ]     |
+------------------------------------------------------------+
```

| Campo | Control | Obligatorio | Datos / Regla | Columna BD |
|---|---|---|---|---|
| Motivo | TextBox | Sí | – | `atenciones_topico.motivo` |
| Medicamento | TextBox | No | – | `atenciones_topico.medicamento` |
| ¿Es alérgico? | CheckBox | No | Al marcarlo se habilita el detalle | `atenciones_topico.es_alergico` |
| Detalle alergia | TextBox | Solo si es alérgico | Deshabilitado si no está marcado | `atenciones_topico.detalle_alergia` |
| Seguro de salud | DropDownList | Sí | Ninguno, SIS, EsSalud, EPS | `atenciones_topico.seguro_salud` |
| Observación | TextBox (multilínea) | No | – | `atenciones_topico.observacion` |

> `fecha_hora` no se pide: la BD la pone sola con la fecha y hora actual.

### Paso 3: Confirmar

```
+------------------------------------------------------------+
| 1. Estudiante  | 2. Atención | 3. Confirmar                |
|------------------------------------------------------------|
|  Revise los datos antes de guardar:                        |
|                                                            |
|  DNI:              12345678                                |
|  Estudiante:       Juan Carlos Pérez Rojas                 |
|  Carrera:          Computación e Informática               |
|  Ciclo / Sección:  Tercero - A                             |
|  Motivo:           Dolor de cabeza                         |
|  Medicamento:      Paracetamol 500 mg                      |
|  Alergia:          No                                      |
|  Seguro:           SIS                                     |
|                                                            |
|                   [ < Anterior ]  [ Guardar atención ]     |
+------------------------------------------------------------+
```

Solo Labels (solo lectura) con lo ingresado en los pasos 1 y 2.

### Paso final: Listo (Complete)

```
+------------------------------------------------------------+
|  La atención se registró correctamente.                    |
|  [Registrar otra atención]   (LinkButton: limpia y vuelve   |
|                               al paso 1)                    |
+------------------------------------------------------------+
```

---

## ZONA 2 – Filtro

```
Filtrar por DNI: [__________]  [Buscar]  [Ver todo]
```

| Control | Función |
|---|---|
| TextBox (DNI) | Filtra los 3 listados por DNI (8 dígitos) |
| Button "Buscar" | Aplica el filtro |
| Button "Ver todo" | Limpia el filtro y muestra todas las atenciones |

Los tres listados de abajo muestran **los mismos datos** (vista `vw_atenciones_topico`).

---

## ZONA 3 – GridView

```
+----+----------+---------------+------------+-------+----+------------------+-----------+-----------+----------+---------+-----------------+
| N° | DNI      | Estudiante    | Carrera    | Ciclo | Sec| Fecha            | Motivo    | Medicam.  | Alérgico | Seguro  |                 |
+----+----------+---------------+------------+-------+----+------------------+-----------+-----------+----------+---------+-----------------+
| 1  | 12345678 | Juan Pérez    | Computación| Tercero| A | 25/10/2026 10:30 | Dolor cab.| Paracet.  |   [ ]    | SIS     | Editar Eliminar |
| 2  | 87654321 | María Quispe  | Administr. | Primero| B | 25/10/2026 11:15 | Dolor est.| Buscapina |   [x]    | ESSALUD | Editar Eliminar |
+----+----------+---------------+------------+-------+----+------------------+-----------+-----------+----------+---------+-----------------+
                                  < 1  2  3 >      (paginación: 5 filas por página)
```

| Columna | Editable | Origen |
|---|---|---|
| N° | No | `id_atencion` (clave del GridView) |
| DNI | No | `dni` |
| Estudiante | No | `nombre_completo` |
| Carrera | No | `carrera` |
| Ciclo | No | `ciclo` |
| Sec. | No | `seccion` |
| Fecha | No | `fecha_hora` |
| Motivo | **Sí** | `motivo` |
| Medicamento | **Sí** | `medicamento` |
| Alérgico | No | `es_alergico` (casilla) |
| Seguro | No | `seguro_salud` |
| Acciones | – | Editar → Guardar / Cancelar, y Eliminar |

Funciones del GridView: **paginación, edición en línea (motivo y medicamento) y eliminación**.

---

## ZONA 4 – Repeater

Tabla simple armada con plantillas (Header / Item / Footer):

```
+---------------+--------------+----------------+----------------+-----------+
| Estudiante    | Carrera      | Ciclo - Sección| Motivo         | Alergia   |
+---------------+--------------+----------------+----------------+-----------+
| Juan Pérez    | Computación  | Tercero - A    | Dolor cabeza   | No        |
| María Quispe  | Administr.   | Primero - B    | Dolor estomacal| Sí - Penic|
+---------------+--------------+----------------+----------------+-----------+
```

| Plantilla | Contenido |
|---|---|
| HeaderTemplate | Inicio de la tabla y fila de títulos |
| ItemTemplate | Una fila por atención: nombre, carrera, ciclo-sección, motivo, alergia |
| FooterTemplate | Cierre de la tabla |

---

## ZONA 5 – DataList

Tarjetas en **3 columnas**:

```
+-------------------------+ +-------------------------+ +-------------------------+
| Juan Carlos Pérez Rojas | | María Elena Quispe F.   | | Luis Alberto Mamani T.  |
| DNI: 12345678           | | DNI: 87654321           | | DNI: 45612378           |
| Computación - Tercero A | | Administración - 1ro B  | | Contabilidad - Quinto C |
| 25/10/2026 10:30        | | 25/10/2026 11:15        | | 25/10/2026 12:00        |
| Motivo: Dolor de cabeza | | Motivo: Dolor estomacal | | Motivo: Torcedura pie   |
| Medic.: Paracetamol     | | Medic.: Buscapina       | | Medic.: Ibuprofeno      |
| Seguro: SIS             | | Seguro: ESSALUD         | | Seguro: NINGUNO         |
+-------------------------+ +-------------------------+ +-------------------------+
```

| Propiedad | Valor |
|---|---|
| RepeatColumns | 3 |
| RepeatDirection | Horizontal |
| ItemTemplate | Una tarjeta por atención con nombre, DNI, carrera-ciclo-sección, fecha, motivo, medicamento y seguro |

---

## Resumen de controles por zona

| Zona | Control de datos pedido en la tarea | Para qué sirve |
|---|---|---|
| 1 | **Wizard** | Registrar la atención en pasos |
| 3 | **GridView** | Listado con paginación, edición y eliminación |
| 4 | **Repeater** | Listado en tabla personalizada |
| 5 | **DataList** | Listado en tarjetas por columnas |

## Datos que llenan los desplegables

| Desplegable | Tabla | Valores |
|---|---|---|
| Carrera | `carreras` | Computación e Informática, Administración, Contabilidad |
| Ciclo | `ciclos` | Primero, Segundo, Tercero, Cuarto, Quinto |
| Sección | `secciones` | A, B, C |
| Seguro de salud | (lista fija en el formulario) | Ninguno, SIS, EsSalud, EPS |
