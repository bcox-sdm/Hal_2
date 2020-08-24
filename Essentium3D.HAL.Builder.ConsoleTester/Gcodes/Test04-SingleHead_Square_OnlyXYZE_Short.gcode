G90
M83

G92 E0	; Reset extruder
G28 X0 Y0	; Home X and Y

G1 Z25 F900	; Movement in Z 
G1 Z20 F300	; Slow movement Z

G1 E-5.00  F300	; Retract
G1 E5 F300 ; Purge
G1 X30 Y20 F12000	; Move lateral to enter the bed

T0

G1 Z0.350 F300
G1 X334.400 Y200.400 F12000
G1 X433.600 Y200.400 E11.5479 F12000
G1 X433.600 Y299.600 E11.5479
G1 X334.400 Y299.600 E11.5479
G1 X334.400 Y200.400 E11.5479
; layer end
; Ending Custom Script

G91 ; Relative coordinates
G1 Z5  F600  ; From last Z position move the bed down
G90; going back to absolute coordinates
G1 X1 Y1 F12000; Move to purge bucke

G1 E-5.00  F300 ; Retract