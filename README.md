# Unity-Teensy Protocol

`XY,Z:v`

- `X` : destination (`T` for Teensy, `U` for Unity)

- `Y,Z` : topic and possible sub-topic

    Unity topics and sub-topics

    - `C` : configuration

        - `AWR` : analog write resolution
    
    - `K` : knee

        - `PERC` : percentage of the bending, from 0 (bent) to 1 (extended)
    
    - `E` : error

        - ``
    
    Teensy topics and sub-topics

    - `S` : sensor

        - `IMUBC` : IMU bending calibration
    
        - `IMUEC` : IMU extension calibration

    - `H` : haptic

        - `ERM` : intensity value of analog write for ERM actuator

- `v` : value
