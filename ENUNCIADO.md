# Universidad Nacional  
**Sede Región Brunca**  
**Campus Pérez Zeledón**  
**Curso:** Sistemas Operativos  
**Profesor:** MSc. Josué Naranjo Cordero  

---

## Proyecto Programado

### 🎯 Objetivo

Aplicar de manera práctica los conocimientos adquiridos sobre la operación e implementación de sistemas operativos, mediante la confección de un sistema de información que simule:

- La ejecución de tareas (procesos).
- El manejo de la exclusión mutua.

---

### 🧩 Descripción del Proyecto

- **Lenguaje de programación:** Libre escogencia (se recomienda **C#**).
- **Sistema a implementar:** Control de ascensores en diversos edificios departamentales.
- **Características:**
  - Ejecución concurrente de varios ascensores.
  - Servicio de traslado por los pisos de los edificios.

---

### 🚦 Reglas de funcionamiento de los ascensores

1. El ascensor **registra una solicitud** de traslado a un piso y se dispone a cumplirla.
2. Debe **respetar el orden** de solicitudes, pero si una de menor prioridad se puede cumplir en el trayecto de otra, también debe hacerlo.
3. Los usuarios externos pueden hacer solicitudes **durante el recorrido**, las cuales deben ser procesadas.
4. Debe existir una **orden especial** que se imponga sobre cualquier otra por jerarquía, activada mediante una combinación específica.
5. Mientras un ascensor **ejecuta una orden especial**, ningún otro puede hacer lo mismo hasta que finalice.
6. Debe existir una **solicitud global** para detener todos los ascensores y reanudarlos después.

---

### 📌 Notas generales

- Uso **simultáneo** de ascensores por edificio o en conjunto.
- Paneles de control en cada piso y dentro de los ascensores.
- Las solicitudes pueden ser para ir a:
  - Piso específico.
  - Azotea.
  - Planta baja.
  - Abrir/Cerrar puerta (requiere detenerse).
- El sistema puede ser **detenido y reanudado** por el usuario en cualquier momento.
- Se debe presentar **visualmente**:
  - Avance de los ascensores.
  - Datos de ubicación.
  - Lista de solicitudes.
  - Próxima solicitud.
  - Prioridad.
- Uso de **hilos de ejecución (threads)** para el funcionamiento paralelo.
- Al iniciar, el usuario debe indicar:
  - Cantidad de edificios.
  - Cantidad de ascensores por edificio.
- **Velocidad de ejecución** debe poder ajustarse.

---

### 👥 Grupos de Trabajo

- Parejas o tríos (según el profesor).
- En caso de estudiante sin pareja, el profesor asigna el grupo.

---

### 📅 Fecha de Entrega

- Según el cronograma establecido por el curso.

---

### 📦 Material a entregar

- Código fuente.
- Ejecutable.

---

### 📝 Notas

- El código debe estar **comentado**.
- El día de entrega se debe **presentar el sistema en ejecución**.
- Cada integrante debe **defender su parte del código**.
- La calificación será **individual**.
- Se valorará la **apariencia gráfica**.

---

## 🧮 Calificación

| Rubro        | Valor | Descripción                         | Valor |
|--------------|-------|-------------------------------------|--------|
| **Sistema**  | 85%   | Código Fuente / Ejecutables         | 5%     |
|              |       | Funcionamiento                      | 65%    |
|              |       | Apariencia                          | 15%    |
| **Documentación** | 5% | Comentarios en el código           | 5%     |
| **Defensa**  | 10%   | Defensa del proyecto                | 10%    |
| **Total**    | 100%  |                                     | 100%   |

---

### ⚙️ Escala de Funcionamiento

| Rubro                                                                 | Descripción                                                    | Valor  |
|------------------------------------------------------------------------|----------------------------------------------------------------|--------|
| Registro de solicitud de traslado                                     | Ingreso de peticiones                                          | 20%    |
| Respetar el orden de solicitudes                                      | Curso normal del ascensor                                      | 10%    |
| Procesar cada petición según el orden correspondiente                 | Integración correcta de solicitudes                            | 25%    |
| Orden especial                                                        | Funcionamiento correcto de esta función                        | 10%    |
| Pausa y reanudación                                                   | Pausar/reanudar ejecución del sistema                          | 5%     |
| Panel de control                                                      | Correcto funcionamiento del panel                              | 5%     |
| Visualización gráfica                                                 | Avance gráfico por ascensor y edificio                         | 20%    |
| Variación de velocidad de ejecución                                   | Ajuste de velocidad en hilos de ejecución                      | 5%     |
| **Total**                                                              |                                                                | **100%** |

---
