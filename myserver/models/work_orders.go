package models

import "time"

type WorkOrder struct {
	BaseModel

	WorkOrderNo       string     `gorm:"column:work_order_no;size:50;uniqueIndex;not null" json:"workOrderNo"`
	PlanID            *uint      `gorm:"index" json:"planId,omitempty"`
	LineID            uint       `gorm:"not null;index" json:"lineId"`
	ProductName       string     `gorm:"size:100;not null" json:"productName"`
	ProductBatchNo    string     `gorm:"size:80;index" json:"productBatchNo"`
	ResponsibleUserID *uint      `gorm:"index" json:"responsibleUserId,omitempty"`
	PlannedQuantity   float64    `gorm:"type:numeric(18,3);not null" json:"plannedQuantity"`
	CompletedQuantity float64    `gorm:"type:numeric(18,3);not null;default:0" json:"completedQuantity"`
	Status            string     `gorm:"size:30;not null;default:pending" json:"status"`
	StartedAt         *time.Time `json:"startedAt,omitempty"`
	FinishedAt        *time.Time `json:"finishedAt,omitempty"`

	Plan            *ProductionPlan `gorm:"foreignKey:PlanID" json:"plan,omitempty"`
	Line            ProductionLine  `gorm:"foreignKey:LineID" json:"line,omitempty"`
	ResponsibleUser *User           `gorm:"foreignKey:ResponsibleUserID" json:"responsibleUser,omitempty"`
}

func (WorkOrder) TableName() string {
	return "work_orders"
}
