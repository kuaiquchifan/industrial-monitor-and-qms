package models

type ProductionLine struct {
	BaseModel

	LineCode string `gorm:"column:line_code;size:50;uniqueIndex;not null" json:"lineCode"`
	Name     string `gorm:"size:100;not null" json:"name"`
	Workshop string `gorm:"size:100" json:"workshop"`
	Status   string `gorm:"size:30;not null;default:running" json:"status"`
	Enabled  bool   `gorm:"not null;default:true" json:"enabled"`
}

func (ProductionLine) TableName() string {
	return "production_lines"
}
