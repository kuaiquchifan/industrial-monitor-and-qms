package models

import "time"

type ProductionPlan struct {
	BaseModel

	PlanNo          string    `gorm:"column:plan_no;size:50;uniqueIndex;not null" json:"planNo"`
	LineID          uint      `gorm:"not null;index" json:"lineId"`
	ProductName     string    `gorm:"size:100;not null" json:"productName"`
	PlannedQuantity float64   `gorm:"type:numeric(18,3);not null" json:"plannedQuantity"`
	ActualQuantity  float64   `gorm:"type:numeric(18,3);not null;default:0" json:"actualQuantity"`
	PlanDate        time.Time `gorm:"type:date;not null;index" json:"planDate"`
	Status          string    `gorm:"size:30;not null;default:planned" json:"status"`

	Line       ProductionLine `gorm:"foreignKey:LineID" json:"line,omitempty"`
	WorkOrders []WorkOrder    `gorm:"foreignKey:PlanID" json:"workOrders,omitempty"`
}

func (ProductionPlan) TableName() string {
	return "production_plans"
}
