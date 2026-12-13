package models

import "time"

const (
	MonitorRecordTelemetry = "telemetry"
	MonitorRecordAlarm     = "alarm"
	MonitorRecordFault     = "fault"
)

type EquipmentMonitorRecord struct {
	BaseModel

	EquipmentID uint      `gorm:"not null;index:idx_monitor_equipment_time,priority:1" json:"equipmentId"`
	RecordType  string    `gorm:"column:record_type;size:30;not null;index" json:"recordType"`
	RecordedAt  time.Time `gorm:"not null;index:idx_monitor_equipment_time,priority:2,sort:desc" json:"recordedAt"`

	Temperature float64 `gorm:"type:numeric(10,2)" json:"temperature"`
	Pressure    float64 `gorm:"type:numeric(10,3)" json:"pressure"`
	MotorSpeed  float64 `gorm:"type:numeric(12,2)" json:"motorSpeed"`
	Current     float64 `gorm:"column:current_value;type:numeric(10,2)" json:"current"`
	Voltage     float64 `gorm:"type:numeric(10,2)" json:"voltage"`
	Power       float64 `gorm:"type:numeric(12,2)" json:"power"`
	LoadPercent float64 `gorm:"type:numeric(6,2)" json:"loadPercent"`
	FlowRate    float64 `gorm:"type:numeric(12,3)" json:"flowRate"`

	Title         string `gorm:"size:150" json:"title"`
	Description   string `gorm:"type:text" json:"description"`
	Level         string `gorm:"size:20;index" json:"level"`
	HandlerID     *uint  `gorm:"index" json:"handlerId,omitempty"`
	ProcessStatus string `gorm:"size:30;index" json:"processStatus"`

	Equipment Equipment `gorm:"foreignKey:EquipmentID" json:"equipment,omitempty"`
	Handler   *User     `gorm:"foreignKey:HandlerID" json:"handler,omitempty"`
}

func (EquipmentMonitorRecord) TableName() string {
	return "equipment_monitor_records"
}
