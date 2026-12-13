package models

import "time"

type Equipment struct {
	BaseModel

	EquipmentCode     string     `gorm:"column:equipment_code;size:50;uniqueIndex;not null" json:"equipmentCode"`
	Name              string     `gorm:"size:100;not null" json:"name"`
	Model             string     `gorm:"size:100" json:"model"`
	Brand             string     `gorm:"size:100" json:"brand"`
	Workshop          string     `gorm:"size:100" json:"workshop"`
	LineID            *uint      `gorm:"index" json:"lineId,omitempty"`
	Supplier          string     `gorm:"size:150" json:"supplier"`
	PurchaseDate      *time.Time `gorm:"type:date" json:"purchaseDate,omitempty"`
	CommissioningDate *time.Time `gorm:"type:date" json:"commissioningDate,omitempty"`
	ServiceLifeYears  int        `gorm:"not null;default:0" json:"serviceLifeYears"`
	RunningHours      float64    `gorm:"type:numeric(18,2);not null;default:0" json:"runningHours"`
	Status            string     `gorm:"size:30;not null;index;default:running" json:"status"`

	Line *ProductionLine `gorm:"foreignKey:LineID" json:"line,omitempty"`
}

func (Equipment) TableName() string {
	return "equipment"
}
