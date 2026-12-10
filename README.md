# Unity-Teensy Protocol

`XY,Z:v`

- `X` : destination (`T` for Teensy, `U` for Unity)

- `Y,Z` : topic and possible sub-topic

    Unity topics and sub-topics

    - `C` : configuration

        - `AWR`     (int)    : analog write resolution
    
    - `K` : knee
    
        - `BPC`              : bended pose calibrated
        
        - `EPC`              : extended pose calibrated

        - `PERC`    (float)  : percentage of the bending, from 0 (bent) to 1 (extended)
    
    - `E` : error
    
        - `IMSG`    (string) : invalid message sent (from Unity to Teensy)

        - `NOIMU`   (string) : no IMU (BNO055) detected
        
        - `NOIMUC`  (string) : no calibration found in the IMU EEPROM
        
        - `IEPC`    (string) : invalid extended pose calibration
    
    Teensy topics and sub-topics

    - `S` : sensor

        - `IMUBC`   (float)  : IMU bending calibration
    
        - `IMUEC`   (float)  : IMU extension calibration

    - `H` : haptic

        - `ERM`     (float)  : intensity value of analog write for ERM actuator

- `v` : value

# Unity-PureData Protocol

- Assessment

    - Toogle audio  (bool)   : turn on/off the audio for the actual movement

    - Bell index    (int)    : set the file index to play

- Path Follow Training

    - `CONFIG`

        - `pft_metro_counts`    (int)
    
    - `PLAY`

        - `pft_toggle_metro`    (bool)

        - `pft_play_metro`      (bool)

        - `pft_play`            (bool)

    - Toggle metro  (bool)   : turn on/off the metronome before the actual movement start

    - Toggle audio  (bool)   : turn on/off the audio for the actual movement

    - Frequency     (int)    : set the frequency of the audio according to the movement
