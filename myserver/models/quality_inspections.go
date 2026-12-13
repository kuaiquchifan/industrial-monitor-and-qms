package models

import "time"

type QualityInspection struct {
	BaseModel

	InspectionNo        string    `gorm:"column:inspection_no;size:60;uniqueIndex;not null" json:"inspectionNo"`
	WorkOrderID         uint      `gorm:"not null;index" json:"workOrderId"`
	ProductName         string    `gorm:"size:100;not null" json:"productName"`
	BatchNo             string    `gorm:"column:batch_no;size:80;index" json:"batchNo"`
	InspectionItems     string    `gorm:"type:text" json:"inspectionItems"`
	InspectionStandard  string    `gorm:"size:255" json:"inspectionStandard"`
	InspectionEquipment string    `gorm:"size:150" json:"inspectionEquipment"`
	InspectorID         *uint     `gorm:"index" json:"inspectorId,omitempty"`
	SampleQuantity      int       `gorm:"not null;default:0" json:"sampleQuantity"`
	PassedQuantity      int       `gorm:"not null;default:0" json:"passedQuantity"`
	FailedQuantity      int       `gorm:"not null;default:0" json:"failedQuantity"`
	DefectType          string    `gorm:"size:80;index" json:"defectType"`
	Disposition         string    `gorm:"size:50" json:"disposition"`
	Result              string    `gorm:"size:30;not null;index" json:"result"`
	InspectionTime      time.Time `gorm:"not null;index" json:"inspectionTime"`

	WorkOrder WorkOrder `gorm:"foreignKey:WorkOrderID" json:"workOrder,omitempty"`
	Inspector *User     `gorm:"foreignKey:InspectorID" json:"inspector,omitempty"`
}

func (QualityInspection) TableName() string {
	return "quality_inspections"
}
