using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// List of errors from Agito Controllers
    /// </summary>
    public enum AgitoErrors
    {
        [Description(" No error")]
        NO_ERROR = 0,

        [Description(" Message is too long")]
        MESSAGE_TOO_LONG = 1,

        [Description(" Illegal axis name in the first letter")]
        ILLEGAL_AXIS = 2,

        [Description(" Syntax error")]
        SYNTAX_ERROR = 3,

        [Description(" Mnemonic too short")]
        MNEMONIC_TOO_SHORT = 4,

        [Description(" Closing bracket expected for array index")]
        CLOSING_BRACKET_EXPECTED = 5,

        [Description(" Array index value is invalid")]
        INDEX_INVALID = 6,

        [Description(" Array index value is out of range")]
        INDEX_VALUE_OUT_OF_RANGE = 7,

        [Description(" Assigned value not valid")]
        ASSIGNED_VALUE_INVALID = 8,

        [Description(" Assigned value out of 32 bits range")]
        ASSIGNED_VALUE_OUT_OF_32BIT = 9,

        [Description(" Invalid character after ']'")]
        INVALID_CHARACTER_AFTER_CLOSING_BRACKET = 10,

        [Description(" unexpected char. '=' or '[' expected")]
        NON_LEGIT_CHAR = 11,

        [Description(" Mnemonic too long")]
        MNEMONIC_TOO_LONG = 12,

        [Description(" Mnemonic not found in built in keywords table")]
        MNEMONIC_NOT_FOUND = 13,

        [Description(" Assigned value out of the range defined for this keyword")]
        ASSIGNED_VALUE_OUT_OF_KEYWORD_RANGE = 14,

        [Description(" The number of received bytes is unexpected")]
        CAN_NUM_BYTES_ERR = 15,

        [Description(" Header must be 0")]
        ILLEGAL_CAN_HEADER = 16,

        [Description(" Recorded data not valid after power up")]
        REC_DATA_NOT_VALID = 17,

        [Description(" Still recording, cannot upload or start recording")]
        STILL_RECORDING = 18,

        [Description(" Cannot start recording of 0 or negative length")]
        REC_LEN_ERR = 19,

        [Description(" Index is larger than max allowed index for this keyword")]
        INDEX_EXCEEDS_ARRAY_SIZE = 20,
	
		[Description("The parameter assignment or function call are not valid during motion.")]
		NOT_ALLOWED_IN_MOTION = 21,  
	
		[Description("The parameter assignment or function call are not valid with motor on.")]
		NOT_ALLOWED_MOTOR_ON = 22,  

        [Description(" Trying to assign value to a read only parameter")]
        READ_ONLY_ASSIGN_ERR = 23,

        [Description(" This keyword requires array index")]
        ARRAY_NEEDS_INDEX = 24,

        [Description(" This keyword does not require an array index")]
        NON_ARRAY_WITH_INDEX = 25,

        [Description(" During save to flash could not unlock")]
        ERR_UNLOCK_FLASH = 26,

        [Description(" Could not erase flash")]
        ERR_ERASING_FLASH = 27,

        [Description(" Error writing to flash")]
        ERR_WRITING_FLASH = 28,

        [Description(" Flash full, not all parameters were saved")]
        FLASH_FULL = 29,

        [Description(" Flash checksum verification during load failed")]
        FLASH_CHECKSUM_ERROR = 30,

        [Description(" Can't do motor on if commutation was not found yet")]
        NOT_ALLOWED_BEFORE_COMMUTATION = 31,

        [Description(" Unexpected data encountered while loading from flash")]
        UNEXPECTED_LOAD_DATA_ERROR = 32,

        [Description(" Can't start recording because one or more of the requested parameters is a function")]
        FUNC_CANT_BE_RECORDED = 33,

        [Description(" Number of parameters * RecLength exceeds the recording array size")]
        TOO_MANY_REC_POINTS = 34,

        [Description(" RecTrigMask = 0 will not enable recording to begin")]
        REC_TRIGMASK_ZERO = 35,

        [Description(" RecStop was activated before a recording was started")]
        NO_RECORDING_TO_STOP = 36,

        [Description(" RecTrigSrc is a function")]
        RECTRIG_NOT_VALID = 37,

        [Description(" RecStop stopped recording before trigger. Data incomplete")]
        REC_STOPPED_WITHOUT_TRIG = 38,

        [Description(" Can't start motion if motor is off")]
        MUST_BE_MOTOR_ON_FOR_MOTION = 39,

        [Description(" Motion mode not supported yet by this firmware version")]
        MOTION_MODE_NOT_SUPPORTED_YET = 40,

        [Description(" Can't begin motion when already in motion")]
        ALREADY_IN_MOTION = 41,

        [Description(" A line checksum error encountered during firmware download")]
        FW_DOWNLOAD_CHECKSUM_ERR = 42,

        [Description(" An unexpected character was received during firmware download")]
        FW_DOWNLOAD_UNEXPECTED_CHAR = 43,

        [Description(" Wrong number of characters in download file line")]
        FW_DOWNLOAD_CHAR_NUM_ERR = 44,

        [Description(" An address within the download file falls out of range")]
        DOWNLOAD_ADDRESS_ERR = 45,

        [Description(" Wrong password entered. Download firmware process aborted")]
        ERR_FW_DOWNLOAD_PASSWORD = 46,

        [Description(" Timeout during firmware download process")]
        ERR_FW_DOWNLOAD_TIMEOUT = 47,

        [Description(" Trying to begin motion with invalid motion mode value")]
        MUST_BE_VALID_MOTION_MODE = 48,

        [Description(" Wrong index in recording parameter")]
        REC_INDEX_ERROR = 49,

        [Description(" This function keyword requires a parameter")]
        FUNCTION_REQUIRES_PARAMETER = 50,

        [Description(" This function keyword does not require a parameter")]
        FUNCTION_DOES_NOT_REQUIRE_PARAMETER = 51,

        [Description(" The numeric stack of the user program is full")]
        USERPROG_NUMERIC_STACK_FULL = 52,

        [Description(" Trying to pop from an empty stack. Please consult PCSuite provider")]
        USERPROG_NUMERIC_STACK_EMPTY = 53,

        [Description(" Pointer to numeric stack is out of range")]
        USER_PROG_STACK_DEPTH_EXCEEDED = 54,

        [Description(" The user program thread indicated is out of range")]
        USER_PROG_THREAD_TOO_HIGH = 55,

        [Description(" Math or Jump function was called without enough data in stack")]
        USER_PROG_NO_OPERANDS_IN_STACK = 56,

        [Description(" Math function called with divisor 0")]
        USER_PROG_DIV_BY_ZERO = 57,

        [Description(" The result of the math function exceeds the allowed numeric range")]
        USER_PROG_RESULT_OUT_OF_RANGE = 58,

        [Description(" Trying to access a location beyond the full area of the stack")]
        USER_PROG_STACK_TOP_EXCEEDED = 59,

        [Description(" Math operation requested does not exist")]
        USER_PROG_NO_SUCH_OPERATION = 60,

        [Description(" Negative power not implemented yet")]
        USER_PROG_NEGATIVE_POWER = 61,

        [Description(" Negative value entered to square root operation")]
        USER_PROG_NEGATIVE_SQRT_VAL = 62,

        [Description(" Math function not yet implemented")]
        USER_PROG_MATH_FUNC_NOT_IMPLEMENTED = 63,

        [Description(" Recording trigger source can't be a function")]
        FUNC_CANT_BE_TRIGGER = 64,

        [Description(" Recording parameter from a non valid axis")]
        REC_AXIS_ERROR = 65,

        [Description(" Recording parameter with CAN code out of range")]
        REC_CANCODE_ERROR = 66,

        [Description(" Recording gap out of range")]
        REC_GAP_ERROR = 67,

        [Description(" Recording trigger source from a non valid axis")]
        REC_TRIGAXIS_ERROR = 68,

        [Description(" Recording trigger source with a CAN code out of range")]
        REC_TRIGCANCODE_ERROR = 69,

        [Description(" Wrong index in recording trigger source")]
        REC_TRIGINDEX_ERROR = 70,

        [Description(" Recording trigger position out of range")]
        REC_TRIGPOS_ERROR = 71,

        [Description(" Recording trigger type out of range")]
        REC_TRIGTYPE_ERROR = 72,

        [Description(" One of the ECAM table indexes into GenData[] is zero")]
        ECAM_TABLE_INDEX_IS_ZERO = 73,

        [Description(" The ECAM table indexes are not organized in growing values")]
        ECAM_WRONG_TABLE_INDEXES = 74,

        [Description(" The ECAM (master) gap has an illegal value of zero")]
        ECAM_ZERO_MASTER_GAP = 75,

        [Description(" The ECAM number of requested cycles has an illegal value of zero")]
        ECAM_ZERO_NUMBER_OF_CYCLES = 76,

        [Description(" ECAM master source with a CAN code out of range")]
        ECAM_MASTER_CAN_CODE_IS_WRONG = 77,

        [Description(" ECAM master source from an invalid axis")]
        ECAM_MASTER_AXIS_IS_WRONG = 78,

        [Description(" Wrong index in ECAM master source")]
        ECAM_MASTER_INDEX_IS_WRONG = 79,

        [Description(" ECAM master source can't be a function")]
        ECAM_MASTER_IS_NOT_PARAM = 80,

        [Description(" ECAM required range of master is outside of the limits of +/-2,000,000,000")]
        ECAM_MASTER_REQUIRED_RANGE_TOO_HIGH = 81,

        [Description(" ECAM table includes at least two consecutive values that differs too much from each other")]
        ECAM_TABLE_DIFFERENCE_TOO_HIGH = 82,

        [Description(" Assigning a value to position is not allowed while Error Mapping is activated")]
        MUST_BE_ERROR_MAPPING_OFF = 83,

        [Description(" Assigning a value to position is not allowed while Auto-Gain is activated")]
        MUST_BE_AUTO_GAIN_OFF = 84,

        [Description(" Assigning a value to position, while motor is on, is not allowed while Input Shaping is activated")]
        SET_POSITION_MUST_BE_INPUT_SHAPING_OFF = 85,

        [Description(" Can't enable motor if the initial delay is not completed")]
        NOT_ALLOWED_BEFORE_INITIAL_DELAY_COMPLETED = 86,

        [Description(" Can't enable motor if CalcFilters failed")]
        NOT_ALLOWED_IF_CALC_FILTERS_FAILED = 87,

        [Description(" Out of range filter definitions, at velocity filter number 1")]
        CALC_FILTERS_FAILED_IN_VEL_FILTER_1 = 88,

        [Description(" Out of range filter definitions, at velocity filter number 2")]
        CALC_FILTERS_FAILED_IN_VEL_FILTER_2 = 89,

        [Description(" Out of range filter definitions, at velocity filter number 3")]
        CALC_FILTERS_FAILED_IN_VEL_FILTER_3 = 90,

        [Description(" Out of range filter definitions, at velocity filter number 4")]
        CALC_FILTERS_FAILED_IN_VEL_FILTER_4 = 91,

        [Description(" Out of range filter definitions, at velocity filter number 5")]
        CALC_FILTERS_FAILED_IN_VEL_FILTER_5 = 92,

        [Description(" Out of range filter definitions, at velocity filter number 6")]
        CALC_FILTERS_FAILED_IN_VEL_FILTER_6 = 93,

        [Description(" Out of range filter definitions, at velocity filter number 7")]
        CALC_FILTERS_FAILED_IN_VEL_FILTER_7 = 94,

        [Description(" Out of range filter definitions, at position filter number 1")]
        CALC_FILTERS_FAILED_IN_POS_FILTER_1 = 95,

        [Description(" Out of range filter definitions, at position filter number 2")]
        CALC_FILTERS_FAILED_IN_POS_FILTER_2 = 96,

        [Description(" Out of range filter definitions, at position filter number 3")]
        CALC_FILTERS_FAILED_IN_POS_FILTER_3 = 97,

        [Description(" Out of range filter definitions, at position filter number 4")]
        CALC_FILTERS_FAILED_IN_POS_FILTER_4 = 98,

        [Description(" Out of range filter definitions, at position filter number 5")]
        CALC_FILTERS_FAILED_IN_POS_FILTER_5 = 99,

        [Description(" Out of range filter definitions, at position filter number 6")]
        CALC_FILTERS_FAILED_IN_POS_FILTER_6 = 100,

        [Description(" Out of range filter definitions, at position filter number 7")]
        CALC_FILTERS_FAILED_IN_POS_FILTER_7 = 101,

        [Description(" Can't enable motor if filters were modified and CalcFilters was not executed")]
        NOT_ALLOWED_IF_FILTERS_MODIFIED = 102,

        [Description(" CalcIden can't perform calculations since recording length is out of min. or max. ranges")]
        CALC_IDEN_NOT_VALID_LENGTH_OF_RECORD = 103,

        [Description(" CalcIden can't perform calculations since number of recorded parameters is not two")]
        CALC_IDEN_NOT_VALID_NUM_OF_REC_PARAMS = 104,

        [Description(" Can't push since FIFO is full")]
        CANT_PUSH_TO_FIFO_WHEN_FULL = 105,

        [Description(" Currently, in FIFO mode, acceleration can't be smaller than 1/Ts")]
        FIFO_ACCELERATION_VALUE_IS_TOO_SMALL = 106,

        [Description(" Can't start FIFO motion if the FIFO is empty")]
        FIFO_IS_EMPTY = 107,

        [Description(" Can't start FIFO motion if the first entry in the FIFO is not a definition of FIFO cycle time")]
        FIFO_MOTION_MUST_START_WITH_FIFO_CYCLE = 108,

        [Description(" Can't start motion by user request while Homing is in process")]
        CANT_START_MOTION_WHILE_HOMING_IS_ON = 109,

        [Description(" There is no user program in the flash")]
        NO_USER_PROGRAM_AVAILABLE = 110,

        [Description(" This keyword can only be used in a user program")]
        USER_PROG_NOT_FROM_COMM = 111,

        [Description(" The user program call stack is full")]
        USERPROG_PROGRAM_STACK_FULL = 112,

        [Description(" The user program call stack is empty")]
        USERPROG_CALL_STACK_EMPTY = 113,

        [Description(" Can't start motion by user request while Static Brake is locked")]
        CANT_START_MOTION_WHILE_STATIC_BRAKE_IS_LOCKED = 114,

        [Description(" Trying to do indirect assignment into unknown array. Check IndirectArray value")]
        INDIRECT_ASSIGN_TO_WRONG_ARRAY = 115,

        [Description(" Trying to do indirect assignment with index out of range for the selected array. Check IndirectIndex")]
        INDIRECT_ASSIGN_INDEX_OUT_OF_RANGE = 116,

        [Description(" Trying to push CNC FIFO type which is out of the allowed range")]
        CNC_FIFO_TYPE_OUT_OF_RANGE = 117,

        [Description(" Trying to push CNC FIFO type but number of involved axes is out of range")]
        CNC_FIFO_WRONG_NUM_OF_INVOLVED_AXES = 118,

        [Description(" Trying to push CNC FIFO type but at least one of the involved axes is out of range")]
        CNC_FIFO_WRONG_INVOLVED_AXIS = 119,

        [Description(" Trying to push CNC FIFO type but the involved axes are not organized properly")]
        CNC_FIFO_WRONG_INVOLVED_AXES_ORDER = 120,

        [Description(" Trying to push CNC FIFO type but the involved axes includes duplicated axis in use")]
        CNC_FIFO_DUPLICATED_INVOLVED_AXIS = 121,

        [Description(" Trying to push CNC FIFO type but we didn't complete pushing parameters to previous segment")]
        CNC_FIFO_CANT_PUSH_TYPE_AT_THIS_TIME = 122,

        [Description(" Trying to push CNC FIFO type but we do not have enough space in CNC FIFO at this time")]
        CNC_FIFO_NOT_ENOUGH_SPACE = 123,

        [Description(" Trying to push parameter into CNC FIFO but there is no open segment to get this parameter")]
        CNC_FIFO_NO_OPEN_SEGMENT = 124,

        [Description(" FIFO is empty, can't perform requested operation")]
        CNC_FIFO_EMPTY = 125,

        [Description(" Segment is in use (now in motion), so can't remove it")]
        CNC_FIFO_SEGMENT_IN_USE = 126,

        [Description(" Trying to begin CNCA, but it is already in use")]
        CNCA_ALREADY_USED = 127,

        [Description(" Trying to start CNC motion, but the FIFO is empty")]
        CNCA_FIFO_EMPTY_ON_BEGIN = 128,

        [Description(" Pushed CNC segment has Speed parameter out of range")]
        CNC_SPEED_PARAM_OUT_OF_RANGE = 129,

        [Description(" Pushed CNC segment has Radius mismatch (center to start point vs. center to end point)")]
        CNC_RADIUS_MISMATCH = 130,

        [Description(" Pushed CNC segment has Direction parameter out of range")]
        CNC_DIRECTION_PARAM_OUT_OF_RANGE = 131,

        [Description(" Pushed CNC segment has Pitch parameter out of range")]
        CNC_PITCH_OUT_OF_RANGE = 132,

        [Description(" Pushed CNC segment has Delay parameter out of range")]
        CNC_DELAY_PARAM_OUT_OF_RANGE = 133,

        [Description(" Pushed CNC segment has Speed Percent parameter out of range")]
        CNC_SPEED_PERCENT_PARAM_OUT_OF_RANGE = 134,

        [Description(" Pushed CNC segment has Acceleration parameter out of range")]
        CNC_ACCELERATION_PARAM_OUT_OF_RANGE = 135,

        [Description(" Pushed CNC segment has Deceleration parameter out of range")]
        CNC_DECELERATION_PARAM_OUT_OF_RANGE = 136,

        [Description(" Pushed CNC segment has Smooth Factor parameter out of range")]
        CNC_JERK_PARAM_OUT_OF_RANGE = 137,

        [Description(" Pushed CNC segment has Corner Radius (or Error) parameter out of range")]
        CNC_CORNER_RADIUS_PARAM_OUT_OF_RANGE = 138,

        [Description(" This type of segment can't be the first motion segment of a CNC motion")]
        CNC_FIFO_TYPE_NOT_ALLOWED_AS_FIRST = 139,

        [Description(" This type of segment can be used only as the first segment of a CNC motion")]
        CNC_FIFO_TYPE_ALLOWED_AS_FIRST_ONLY = 140,

        [Description(" The first segment is Set Positions, but it is not referring exactly to the list of member axes")]
        CNCA_SET_POSITIONS_DOES_NOT_DEFINE_ALL = 141,

        [Description(" The first segment is Set Positions, but its values does not match the current positions")]
        CNCA_SET_POSITIONS_WRONG_VALUES = 142,

        [Description(" ARC segment center definition gives different radiuses to start and end points")]
        CNC_ARC_SEGMENT_INCONSISTENT_RADIUS = 143,

        [Description(" Helix segment center definition gives different radiuses to start and end points")]
        CNC_HELIX_SEGMENT_INCONSISTENT_RADIUS = 144,

        [Description(" Helix segment definitions create inconsistent end point")]
        CNC_HELIX_SEGMENT_INCONSIST_END_POINT = 145,

        [Description(" An error occurred in RJ45 RS232 receive")]
        SCIC_RCV_ERROR = 146,

        [Description(" An error occurred in mini USB RS232 receive")]
        SCIB_RCV_ERROR = 147,

        [Description(" Out of range filter definitions (frequency), at UPM_RPT_LEVEL_RANGE_FILTER_1")]
        CALC_FILTERS_FAILED_IN_EPPMODELRANGE_FILTER_1_FREQ = 148,

        [Description(" Out of range filter definitions (damping), at UPM_RPT_LEVEL_FILTER_1")]
        CALC_FILTERS_FAILED_IN_EPPMODELRANGE_FILTER_1_DAMPING = 149,

        [Description(" UPM RPT function not done, for the motion length plus extended UPM_RPT_Time out of memory")]
        EPP_MOTION_LENGTH_OUTOFRANGE = 150,

        [Description(" Error in remote Central-i unit communication")]
        CI_COMMUNICATION_ERR = 151,

        [Description(" The detected Central-i device type is not the same as the user entered")]
        CI_UNEXPECTED_DEVICE_TYPE = 152,

        [Description(" The Central-i transmit buffer is full")]
        CI_TX_BUFFER_FULL = 153,

        [Description(" Central-i background offline message timed out")]
        CI_BG_TIMEOUT = 154,

        [Description(" Unknown")]
        EXTENDED_PROTOCOL_ANOTHER_UNIT_ADDRESS = 155,

        [Description(" Can't start a motion while not in Position Operation Mode")]
        CANT_START_MOTION_WHILE_NOT_IN_POS_MODE = 156,

        [Description(" Can't GoToPosMode from Velocity Operation Mode. Only from Current Operation Mode")]
        CANT_GO_TO_POS_FROM_VEL = 157,

        [Description(" The requested connection is already active")]
        CI_ALREADY_CONNECTED_ERR = 158,

        [Description(" This request is valid only for active (connected) Central-i ports")]
        CI_PORT_NOT_ACTIVE = 159,

        [Description(" First type non zero and is currently not supported")]
        ETHERNET_MESSAGETYPE_NOT_SUPPORTED = 160,

        [Description(" Can't begin a motion if the final target position is outside of the software position limits, RevPLim or FwdPLim")]
        FINAL_TARGET_IS_OUTSIDE_OF_POS_LIMITS = 161,

        [Description(" Can't begin a motion if inside RLS (or FLS) and the direction of the motion is into the limit")]
        DO_NOT_ALLOW_MOTION_INTO_RLS_OR_FLS = 162,

        [Description(" Can't assign a position value that is outside the software position limits (RevPLim to FwdPLim)")]
        SET_POSITION_MUST_BE_WITHIN_POS_LIMITS = 163,

        [Description(" Can't start a motion at this motion mode if outside of the software position limits. Use PTP, Jogging of Velocity Joystick modes")]
        CANT_START_MOTION_IF_OUT_OF_POS_LIMITS = 164,

        [Description(" Can't find the requested task number")]
        USER_PROGRAM_TASK_DOES_NOT_EXIST = 165,

        [Description(" Can't find the requested function number")]
        USER_PROGRAM_FUNC_DOES_NOT_EXIST = 166,

        [Description(" Operation not allowed when this thread is already running")]
        USER_PROGRAM_ALREADY_RUNNING = 167,

        [Description(" Operation not allowed when any of the threads is running")]
        USER_PROGRAM_IS_RUNNING = 168,

        [Description(" Can't run user program: end of user program has been reached")]
        USER_PROGRAM_REACHED_END = 169,

        [Description(" Can't connect an amplifier to this port")]
        CI_PORT_AMP_NOT_ALLOWED = 170,

        [Description(" Wrong user program checksum")]
        USER_PROGRAM_CHECKSUM_ERR = 171,

        [Description(" Index for UserParam/GenData assignment within CNC segment is out of range")]
        CNC_ARRAY_INDEX_PARAM_OUT_OF_RANGE = 172,

        [Description(" Axis for DOutPort assignment within CNC segment is out of range")]
        CNC_AXIS_PARAM_OUT_OF_RANGE = 173,

        [Description(" Value for DOutPort assignment within CNC segment is out of range")]
        CNC_DOUTPORT_PARAM_OUT_OF_RANGE = 174,

        [Description(" The device is not an amplifier. Keyword use not relevant")]
        CI_DEVICE_NOT_AMPLIFIER = 175,

        [Description(" The amplifier current is different from DSP support")]
        CI_AMP_CURRENT_WRONG = 176,

        [Description(" An unexpected character was received during user program download")]
        UP_DOWNLOAD_UNEXPECTED_CHAR = 177,

        [Description(" A Keyword of property Func attribute type was inquired but is not supported by AllStat")]
        ALL_STAT_PROPERTY_TYPE_NOT_SUPPORTED = 178,

        [Description(" Communication type for executed keyword is not supported by the currently connected connection type")]
        COMMTYPE_FOR_KEYWORD_NOT_SUPPORTED = 179,

        [Description(" Total received bytes by controller do not match the number of bytes that are expected")]
        ETHERNET_SPECIFIC_BULK_MESSAGE_TOTAL_BYTES_NOT_VALID = 180,

        [Description(" The number of received parameters does not match the specified type")]
        CNCAPUSHSEG_NUM_OF_PARAMS_INVALID_FOR_SPECIFIED_TYPE = 181,

        [Description(" The user program call stack was found to be full while trying to call an event function")]
        USERPROG_PROGRAM_STACK_FULL_ON_EVENT = 182,

        [Description(" Can't find the requested event function number")]
        USER_PROGRAM_EVENT_FUNC_DOES_NOT_EXIST = 183,

        [Description(" This keyword is not supported as part of Bulk Messaging")]
        KEYWORD_NOT_SUPPORTED_IN_BULK = 184,

        [Description(" It is not allowed to push a keyword of type Function into the stack")]
        PUSH_PARAM_NOT_ALLOWED_FOR_FUNC_KEYWORD = 185,

        [Description(" The relay of the remote amplifier is still open")]
        CI_DEVICE_RELAY_OFF = 186,

        [Description(" Can't GoToForceMode from Current Operation Mode. Only from Position or Velocity Operation Modes")]
        CANT_GO_TO_FORCE_FROM_CURR = 187,

        [Description(" Pushed CNC segment has Number of Full Cycles parameter out of range (must be 0 or positive)")]
        CNC_ARC_ILLEGAL_NUMBER_OF_CYCLES = 188,

        [Description(" Relative/Absolute as first segment of a CNC motion can't set Absolute mode")]
        CNC_WRONG_RELATIVE_ABSOLUTE_FIRST = 189,

        [Description(" This CNC is in motion. Can't clear the CNC FIFO")]
        CNC_IN_MOTION_CANT_CLEAR_FIFO = 190,

        [Description(" Can't go to Current or Force mode when in CNC motion")]
        CANT_GO_TO_CURRENT_OR_FORCE_WHEN_CNC = 191,

        [Description(" The VecMemberAxes parameter must include the axis to which Begin is sent for vector motion")]
        VEC_MEMBER_AXES_NOT_INCLUDE_THIS_AXIS = 192,

        [Description(" The motor of one of the vector member axes, as defined by VecMemberAxes, is not enabled")]
        VEC_MEMBER_AXIS_IS_NOT_MOTOR_ON = 193,

        [Description(" One of the vector member axes, as defined by VecMemberAxes, is not in vector motion mode")]
        VEC_MEMBER_AXIS_IS_NOT_VEC_MOTION_MODE = 194,

        [Description(" One of the vector member axes, as defined by VecMemberAxes, is already in motion")]
        VEC_MEMBER_AXIS_IS_ALREADY_IN_MOTION = 195,

        [Description(" Not enough vector member axes (VecMemberAxes must define at least two member axes)")]
        VEC_NOT_ENOUGH_MEMBER_AXES = 196,

        [Description(" Vector ARC mode is valid only with exactly two member axes")]
        VEC_ARC_NOT_TWO_MEMBER_AXES = 197,

        [Description(" Vector ARC center definition gives different radiuses to start and end points")]
        VEC_ARC_SEGMENT_INCONSISTENT_RADIUS = 198,

        [Description(" Can't begin a motion if the final target position (for one of the member axes) is outside of the software position limits, RevPLim or FwdPLim. Or, for ARC type, if one of the members is now outside of position software limit")]
        VEC_MEMBER_AXIS_TARGET_SW_LIMIT = 199,

        [Description(" Can't begin a motion if we are inside RLS (or FLS) and the direction of the motion (for one of the member axes) is into the limit. Or, for ARC type, if one of the members is now inside a limit switch")]
        VEC_MEMBER_AXIS_INTO_LIMIT_SWITCH = 200,

        [Description(" Axis selection for UserParam/GenData assignment within CNC segment is out of range")]
        CNC_ARRAY_SELECTION_PARAM_OUT_OF_RANGE = 201,

        [Description(" Axis selection for UserParam/GenData within CNC segment is out of range")]
        CNC_ARRAY_AXIS_PARAM_OUT_OF_RANGE = 202,

        [Description(" Trigger type of Wait Array CNC segment is out of range")]
        CNC_WAIT_ARRAY_TRIGGER_OUT_OF_RANGE = 203,

        [Description(" The last motion segment has a non zero end speed and this segment can't continue it (not the same involved axes or a motion-blocking segment)")]
        CNC_NON_CONTINUOUS_MOTION = 204,

        [Description(" Pushed CNC segment has Corner Type parameter out of range")]
        CNC_CORNER_TYPE_PARAM_OUT_OF_RANGE = 205,

        [Description(" Pushed CNC segment has Corner Axis Acceleration parameter out of range")]
        CNC_CORNER_ACCELERATION_PARAM_OUT_OF_RANGE = 206,

        [Description(" Pushed CNC segment has Minimal Angle For Corner parameter out of range")]
        CNC_MINIMAL_ANGLE_FOR_CORNER_PARAM_OUT_OF_RANGE = 207,

        [Description(" Automatic Corner Motion segment is not allowed after the first Linear Motion segment if Set Initial Positions segment is not used")]
        CNC_FIFO_AUTOMATIC_CORNER_NOT_ALLOWED = 208,

        [Description(" Automatic Corner Motion segment must have all its dummy parameters with value of zero")]
        CNC_AUTOMATIC_CORNER_DUMMY_NOT_ALL_ZERO = 209,

        [Description(" Automatic Corner Motion segment must appear following a Linear Motion segment with 2 axes (non-motion segments are ignored)")]
        CNC_AUTOMATIC_CORNER_MUST_BE_AFTER_LINEAR = 210,

        [Description(" Not enough arguments in the Call stack. Please consult PCSuite provider")]
        USER_PROG_NO_OPERANDS_IN_CALL_STACK = 211,

        [Description(" PeakTime, ContCL or PeakCL must not be zero")]
        CURR_LIM_RELATED_VAL_ZERO = 212,

        [Description(" Encoder type is not supported by this product")]
        ENCODER_TYPE_NOT_SUPPORTED = 213,

        [Description(" To change CIDeviceType or AmpType first disconnect the active unit")]
        CI_CONNECTED_NOT_ALLOWED = 214,

        [Description(" The value entered in PStatParams is invalid")]
        PSTAT_PARAMS_ERR = 215,

        [Description(" Device type is PWM amplifier and ampType is analog or adapter with PWM ampType")]
        CI_DEVTYPE_AND_AMPTYPE_MISMATCH = 216,

        [Description(" Input Shaping frequency is out of range")]
        INPUT_SHAPING_FREQ_OUT_OF_RANGE = 217,

        [Description(" Input Shaping parameters do not match. Please review the manual")]
        INPUT_SHAPING_PARAMS_MISMATCH = 218,

        [Description(" Can't perform event correction if the error mapping is not activated")]
        EVENT_CORRECT_MUST_BE_ERROR_MAPPING = 219,

        [Description(" Can't perform event correction if first error mapping encoder is not the main encoder of this axis")]
        EVENT_CORRECT_MUST_BE_FIRST_ENCODER = 220,

        [Description(" Can't perform event correction if the other axes are not enabled or are in motion")]
        EVENT_CORRECT_MUST_BE_OTHER_AXES_STANDING = 221,

        [Description(" Can't perform event correction if the other axes are not using their main encoders")]
        EVENT_CORRECT_MUST_BE_MAIN_ENCODERS = 222,

        [Description(" Indirect accessing of a controller parameter (pointer) for reading, does not point to a legal parameter")]
        USER_PROG_ILLEGAL_COMPLEX_CAN_CODE = 223,

        [Description(" The numeric stack does not have enough free space for the returned arguments. Please consult PCSuite provider")]
        USERPROG_NUMERIC_STACK_NOT_ENOUGH_SPACE = 224,

        [Description(" Event function with input and/or output arguments is not allowed. Please consult PCSuite provider")]
        USERPROG_EVENT_FUNCTION_WITH_ARGUMENTS = 225,

        [Description(" Pushed CNC segment has Corner Radius Method parameter out of range")]
        CNC_CORNER_RADIOUS_METHOD_PARAM_OUT_OF_RANGE = 226,

        [Description(" Pushed CNC segment has Axis Acceleration Limit Type parameter out of range")]
        CNC_AXIS_ACC_LIMIT_TYPE_PARAM_OUT_OF_RANGE = 227,

        [Description(" Pushed CNC segment has Maximal Axis Acceleration parameter out of range")]
        CNC_MAX_AXIS_ACCLERATION_PARAM_OUT_OF_RANGE = 228,

        [Description(" Pushed CNC segment has Axes Velocity Jump Mode parameter out of range")]
        CNC_AXES_VELOCITY_JUMP_MODE_PARAM_OUT_OF_RANGE = 229,

        [Description(" Pushed CNC segment has Axes Velocity Maximal Jump parameter out of range")]
        CNC_MAX_AXES_VELOCITY_JUMP_PARAM_OUT_OF_RANGE = 230,

        [Description(" User1 debug mode, controller received an incoming 0x13 command with keyword that is not supported within command 0x13")]
        USER1_DEBUG_MODE_KEYWORD_NOT_ALLOWED = 231,

        [Description(" This keyword is not supported in FW versions for User1")]
        USER1_NOT_SUPPORTED = 232,

        [Description(" This keyword is supported only for User1 special product")]
        USER1_ONLY_SUPPORTED = 233,

        [Description(" At least one of the plant model entries is illegal")]
        CALC_FILTERS_FAILED_IN_PLANT_MODEL = 234,

        [Description(" Download Firmware is only available via Ethernet connection")]
        DOWNLOAD_FW_ONLY_ETHERNET = 235,

        [Description(" No valid plant model (PlantModel[]) for UPM_RPT calculation")]
        EPP_CALC_NO_VALID_PLANT_MODEL = 236,

        [Description(" This functionality is not yet supported by this FW version")]
        NOT_SUPPORTED_YET_IN_THIS_VERSION = 237,

        [Description(" The remote CAN Access failed due to time-out when waiting for send or receive to/from the remote unit")]
        REMOTE_CAN_ACCESS_TIMEOUT = 238,

        [Description(" The remote CAN Access replied with an error (error code is stored at RemoteCANVal)")]
        REMOTE_CAN_ACCESS_ERROR_REPLY = 239,

        [Description(" The remote CAN Access receive a reply it can't interpret")]
        REMOTE_CAN_ACCESS_UNKNOWN_ERROR = 240,

        [Description(" The overall (sum) of continuous current limitation (ContCL) of all axes is too high (greater than 28,000mA)")]
        DRV02_TOO_HIGH_OVERALL_CURRENT = 241,

        [Description(" This function is not supported in this controller type")]
        NOT_SUPPORTED_IN_THIS_CONTROLLER = 242,

        [Description(" Download FPGA encountered an unknown FPGA type")]
        FPGA_DEVICE_NOT_RECOGNIZED = 243,

        [Description(" A faulty FPGA has been detected. Try to re-download the FPGA code, or consult Agito support")]
        FAULTY_FPGA = 244,

        [Description(" The FPGA in this unit does not match the FW (variant and full scale), consult Agito support")]
        AG100_FPGA_FW_DONOT_MATCH = 245,

        [Description(" The parameter assignment or function call are not valid with one of SparkOn[x] on")]
        NOT_ALLOWED_SPARK_ON = 800,

        [Description(" Abort signal was detected")]
        CON_FLT_ABORT = 1001,

        [Description(" Short from motor phase to ground")]
        CON_FLT_SHORT = 1002,

        [Description(" Encoder error (disconnected or other errors)")]
        CON_FLT_ENCODER_ERROR = 1003,

        [Description(" FPGA watchdog not received")]
        CON_FLT_WATCH_DOG = 1004,

        [Description(" PWM dead time too short")]
        CON_FLT_DEAD_TIME = 1005,

        [Description(" Hall input disconnected")]
        CON_FLT_HALLS_DISCONNECTED = 1006,

        [Description(" Motor is stuck")]
        CON_FLT_MOTOR_STUCK = 1007,

        [Description(" Bus Voltage too high")]
        CON_FLT_BUS_OVER_VOLTAGE = 1008,

        [Description(" Bus Voltage too low")]
        CON_FLT_BUS_UNDER_VOLTAGE = 1009,

        [Description(" Logic Voltage too high")]
        CON_FLT_LOGIC_OVER_VOLTAGE = 1010,

        [Description(" Logic Voltage too low")]
        CON_FLT_LOGIC_UNDER_VOLTAGE = 1011,

        [Description(" Bus current too high")]
        CON_FLT_HIGH_BUS_CURRENT = 1012,

        [Description(" Phase A current too high")]
        CON_FLT_PHASE_A_CURRENT = 1013,

        [Description(" Phase B current too high")]
        CON_FLT_PHASE_B_CURRENT = 1014,

        [Description(" Phase C current too high")]
        CON_FLT_PHASE_C_CURRENT = 1015,

        [Description(" Motor current too high")]
        CON_FLT_MOTOR_CURRENT = 1016,

        [Description(" Driver power exceeds limit")]
        CON_FLT_OVER_DRIVER_POWER = 1017,

        [Description(" IPM temperature too high")]
        CON_FLT_HIGH_IPM_TEMP = 1018,

        [Description(" Velocity too high")]
        CON_FLT_HIGH_VELOCITY = 1019,

        [Description(" Position error exceeds limit")]
        CON_FLT_HIGH_POS_ERR = 1020,

        [Description(" Velocity error exceeds limit")]
        CON_FLT_HIGH_VEL_ERR = 1021,

        [Description(" CPU temperature too high")]
        CON_FLT_HIGH_CPU_TEMP = 1022,

        [Description(" Bus Voltage too high - exceed abs. limit")]
        CON_FLT_BUS_OVER_VOLTAGE_ABS = 1023,

        [Description(" STO1 activated")]
        CON_FLT_STO1 = 1024,

        [Description(" Over current detected on motor A")]
        CON_FLT_OVERCURR_A = 1025,

        [Description(" Auxiliary encoder error (disconnected or other errors)")]
        CON_FLT_AUX_ENC_ERROR = 1026,

        [Description(" IPM fault")]
        CON_FLT_IPM_FAULT = 1027,

        [Description(" Selected encoder type is not supported")]
        CON_FLT_UNKNOWN_ENCODER_TYPE = 1028,

        [Description(" Selected aux. encoder type is not supported")]
        CON_FLT_UNKNOWN_AUX_ENCODER_TYPE = 1029,

        [Description(" ECAM master changed too much")]
        CON_FLT_ECAM_MASTER_TOO_FAST = 1030,

        [Description(" FIFO segment with too low acceleration")]
        CON_FLT_FIFO_TOO_SMALL_ACCLERATION = 1031,

        [Description(" Encoder modulus used with input shaping")]
        CON_FLT_IMPROPER_MODULUS_USAGE = 1032,

        [Description(" Fault was detected during power on BIT")]
        CON_FLT_BIT_FAILED = 1033,

        [Description(" STO2 activated or internal amp. power failure")]
        CON_FLT_STO2_OR_VCC_DRIVE = 1034,

        [Description(" AC Power supply to the control was cut off")]
        CON_FLT_CONTROL_AC_POWER_CUTOFF = 1035,

        [Description(" Over current detected on motor B")]
        CON_FLT_OVERCURR_B = 1036,

        [Description(" Over continuous current at Linear Amplifier")]
        CON_FLT_LINEAR_AMPLIFIER_OVER_CURR_CONT = 1037,

        [Description(" Over voltage at Linear Amplifier")]
        CON_FLT_LINEAR_AMPLIFIER_OVER_VOLTAGE = 1038,

        [Description(" Conflicting values in AmpType of axes")]
        CON_FLT_LINEAR_PWM_AMPLIFIER_CONFLICT = 1039,

        [Description(" Motor temperature too high")]
        CON_FLT_HIGH_MOTOR_TEMP = 1040,

        [Description(" Unexpected error code. Please consult PCSuite provider")]
        CON_FLT_RESERVED1 = 1041,

        [Description(" Amplifier isolated 5v fault")]
        CON_FLT_5V_ISO = 1042,

        [Description(" CI Communication was disconnected")]
        CON_FLT_CI_DISCONNECTED = 1043,

        [Description(" Motor current over I2T")]
        CON_FLT_MOTOR_I2T = 1044,

        [Description(" Force error exceeds limit")]
        CON_FLT_HIGH_FORCE_ERR = 1045,

        [Description(" Force control: analog force fdbk not defined")]
        CON_FLT_NO_FORCE_FEEDBACK = 1046,

        [Description(" A 5v pin is overloaded. Check your HW connections!")]
        CON_FLT_5V_FAULT = 1047,

        [Description(" Other member axis got motor off")]
        CON_FLT_CNC_MEMBER_UNEXPECTED_MOTOR_OFF = 1048,

        [Description(" Dual Loop high difference between velocities")]
        CON_FLT_DUAL_STUCK = 1049,

        [Description(" External fault input (for example: of external drive) is activated")]
        CON_FLT_FAULT_INPUT = 1050,

        [Description(" Internal relay is still switched off. Try waiting more time after power on before enabling the motor")]
        CON_FLT_INRUSH_RESISTOR = 1051,

        [Description(" STO2 activated")]
        CON_FLT_STO2 = 1052,

        [Description(" AmpType value not allowed for this product")]
        CON_FLT_AMP_TYPE_ERROR = 1053,

        [Description(" At least one required phase of the AC Power inputs was cut off")]
        CON_FLT_MOTOR_AC_POWER_CUTOFF = 1054,

        [Description(" Position error exceeds limit in open-loop")]
        CON_FLT_HIGH_POS_ERR_OL = 1055,

        [Description(" Velocity error exceeds limit in open-loop")]
        CON_FLT_HIGH_VEL_ERR_OL = 1056,

        [Description(" Force error exceeds limit in open-loop")]
        CON_FLT_HIGH_FORCE_ERR_OL = 1057,

        [Description(" Undervoltage detected on 10.5v supply (8v threshold)")]
        CON_FLT_UNDERVOLTAGE = 1058,

        [Description(" Over current detected on motor C")]
        CON_FLT_OVERCURR_C = 1059,

        [Description(" Product temperature (BoardTemp) too high")]
        CON_FLT_HIGH_BOARD_TEMP = 1060,

        [Description(" Objet: Bus voltage emergency by FPGA")]
        CON_FLT_BUS_VOLTAGE_FAULT = 1080,

        [Description(" Objet: Sticky bits detected by FPGA")]
        CON_FLT_STICKY_PULSES = 1081,

        [Description(" SPARK: Kill input switch was detected")]
        CON_FLT_KILL_INPUT = 1180,

        [Description(" User1: Gear tracking error too high")]
        CON_FLT_GEAR_TRACKING_ERROR = 1300,

        [Description(" Phase A current too high, detected by FPGA")]
        CON_FLT_PHASE_A_CURRENT_FW = 1301,

        [Description(" Phase B current too high, detected by FPGA")]
        CON_FLT_PHASE_B_CURRENT_FW = 1302,

        [Description(" Phase C current too high, detected by FPGA")]
        CON_FLT_PHASE_C_CURRENT_FW = 1303,

        [Description(" Allegro fault output was activated")]
        CON_FLT_ALEGRO_FAULT = 1304,

        [Description(" FPGA shut down the 28v")]
        CON_FLT_28V_NO_REASON = 1305,

        [Description(" Load() found array in Flash smaller than expected")]
        LOAD_WARNING_INCREASED_ARRAY_SIZE = 2001,

        [Description(" Load() found array in Flash longer than expected")]
        LOAD_WARNING_UNEXPECTED_FLASH_CONTENT = 2002,

        [Description(" Load() found a value in the Flash to be out of range")]
        LOAD_WARNING_OUT_OF_VALUE_LIMITS = 2003,

        [Description(" Load() reached an unexpected empty CAN code")]
        LOAD_WARNING_UNEXPECTED_EMPTY_FLASH = 2004,

        [Description(" Load() found more axes than expected in the flash")]
        LOAD_WARNING_INCREASED_NUM_OF_AXES = 2005,

        [Description(" Load() found less axes than expected in the flash")]
        LOAD_WARNING_DECREASED_NUM_OF_AXES = 2006,

        [Description(" Input shaping function detected wrong or out-of-rage parameters (frequency or damping)")]
        INPUT_SHAPING_ILLEGAL_PARAMETERS = 2007,

        [Description(" Motor power limitation can't be set due to wrong parameters. It was set to Peak 200mA and Continuous 100mA")]
        MOTOR_POWER_LIMIT_ILLEGAL_PARAMETERS = 2008,

        [Description(" An invalid complex CAN code was entered in PStatParams")]
        PSTAT_WARNING_PARAMETER_INVALID = 2009,

        [Description(" Too many functions were assigned to digital inputs")]
        DINMODE_WARNING_TOO_MANY_FUNCS = 2010,

        [Description(" The source axis for DOutMode is invalid")]
        DOUTMODE_WARNING_INVALID_AXIS = 2011,

        [Description(" Too many functionalities were assigned to DOutMode")]
        DOUTMODE_WARNING_TOO_MANY_FUNCS = 2012,

        [Description(" The functionality assigned to AInMode exceeds the existing range")]
        AINMODE_OUT_OF_RANGE = 2013,

        [Description(" The flash ID is different from expected")]
        LOAD_WARNING_WRONG_FLASH_ID = 2014,

        [Description(" User program initialization found a wrong checksum in the Flash")]
        BAD_CHECKSUM_USER_PROGRAM = 2015,

        [Description(" User program initialization found a wrong content in the Flash")]
        BAD_CONTENT_USER_PROGRAM = 2016,

        [Description(" The last reset was caused by watchdog event")]
        SPARK_LAST_RESET_BY_WATCHDOG = 2180,

        [Description(" HVS-100AG: RLS while in normal mode")]
        HVS_UNEXPECTED_RLS_SWITCH = 2181,

        [Description(" HVS-100AG: FLS while in normal mode")]
        HVS_UNEXPECTED_FLS_SWITCH = 2182,

        [Description(" Empty message is not allowed")]
        PCSUITE_EMPTY_MESSAGE = 4000,

        [Description(" Bulk message supports up to 100 components")]
        PCSUITE_BULK_MESSAGE_TOO_LONG = 4001,

        [Description(" Bulk message reply is in unexpected format")]
        PCSUITE_BULK_MESSAGE_FAULT = 4002,
    }
}
