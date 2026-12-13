package main

import (
	"log"
	"time"

	"myserver/config"
	"myserver/db"
	"myserver/models"

	"golang.org/x/crypto/bcrypt"
	"gorm.io/gorm"
)

func main() {
	cfg := config.LoadConfig()

	database, err := db.NewDatabase(cfg)
	if err != nil {
		log.Fatal(err)
	}

	sqlDB, err := database.DB.DB()
	if err != nil {
		log.Fatal("获取数据库连接池失败: ", err)
	}
	defer func() {
		if err := sqlDB.Close(); err != nil {
			log.Printf("关闭数据库连接失败: %v", err)
		}
	}()

	if err := db.AutoMigrate(database); err != nil {
		log.Fatal("数据库迁移失败: ", err)
	}

	if err := seedData(database); err != nil {
		log.Fatal("初始化数据失败: ", err)
	}

	log.Println("数据初始化完成")
}

func seedData(database *db.DB) error {
	passwordHash, err := bcrypt.GenerateFromPassword(
		[]byte("password123"),
		bcrypt.DefaultCost,
	)
	if err != nil {
		return err
	}

	return database.Transaction(func(tx *gorm.DB) error {
		// 1. 用户
		users := []models.User{
			{
				Username:     "admin",
				PasswordHash: string(passwordHash),
				DisplayName:  "系统管理员",
				Role:         "admin",
				Enabled:      true,
			},
			{
				Username:     "operator1",
				PasswordHash: string(passwordHash),
				DisplayName:  "生产操作员",
				Role:         "operator",
				Enabled:      true,
			},
			{
				Username:     "viewer1",
				PasswordHash: string(passwordHash),
				DisplayName:  "只读用户",
				Role:         "viewer",
				Enabled:      true,
			},
		}

		for i := range users {
			if err := tx.
				Where("username = ?", users[i].Username).
				FirstOrCreate(&users[i]).Error; err != nil {
				return err
			}
		}

		// 2. 生产线
		lines := []models.ProductionLine{
			{
				LineCode: "LINE-001",
				Name:     "第一车间铸造线",
				Workshop: "第一车间",
				Status:   "running",
				Enabled:  true,
			},
			{
				LineCode: "LINE-002",
				Name:     "第二车间装配线",
				Workshop: "第二车间",
				Status:   "running",
				Enabled:  true,
			},
		}

		for i := range lines {
			if err := tx.
				Where("line_code = ?", lines[i].LineCode).
				FirstOrCreate(&lines[i]).Error; err != nil {
				return err
			}
		}

		// 3. 物料
		materials := []models.Material{
			{
				MaterialCode:      "MAT-STEEL-001",
				Name:              "碳钢板材",
				Specification:     "Q235B 3mm",
				Unit:              "kg",
				Category:          "钢材",
				Supplier:          "华东钢铁有限公司",
				StorageLocation:   "原料仓A-01",
				TotalQuantity:     12000,
				AvailableQuantity: 8400,
				ReservedQuantity:  2400,
				PendingQuantity:   900,
				BlockedQuantity:   300,
				MinimumStock:      2000,
				UnitPrice:         6.85,
				Enabled:           true,
			},
			{
				MaterialCode:      "MAT-MOTOR-001",
				Name:              "伺服电机",
				Specification:     "1.5kW 220V",
				Unit:              "pcs",
				Category:          "电气部件",
				Supplier:          "德信自动化设备公司",
				StorageLocation:   "备件仓B-02",
				TotalQuantity:     120,
				AvailableQuantity: 80,
				ReservedQuantity:  25,
				PendingQuantity:   10,
				BlockedQuantity:   5,
				MinimumStock:      20,
				UnitPrice:         1850,
				Enabled:           true,
			},
		}

		for i := range materials {
			if err := tx.
				Where("material_code = ?", materials[i].MaterialCode).
				FirstOrCreate(&materials[i]).Error; err != nil {
				return err
			}
		}

		// 4. 设备
		line1ID := lines[0].ID
		line2ID := lines[1].ID
		purchaseDate1 := time.Date(2023, 6, 15, 0, 0, 0, 0, time.Local)
		purchaseDate2 := time.Date(2024, 2, 20, 0, 0, 0, 0, time.Local)

		equipment := []models.Equipment{
			{
				EquipmentCode:     "EQ-PRESS-001",
				Name:              "数控液压机",
				Model:             "YH-500T",
				Brand:             "华工机械",
				Workshop:          "第一车间",
				LineID:            &line1ID,
				Supplier:          "华工机械有限公司",
				PurchaseDate:      &purchaseDate1,
				CommissioningDate: &purchaseDate1,
				ServiceLifeYears:  10,
				RunningHours:      3560.5,
				Status:            "running",
			},
			{
				EquipmentCode:     "EQ-ROBOT-001",
				Name:              "六轴装配机器人",
				Model:             "RB-250",
				Brand:             "新松",
				Workshop:          "第二车间",
				LineID:            &line2ID,
				Supplier:          "新松自动化设备公司",
				PurchaseDate:      &purchaseDate2,
				CommissioningDate: &purchaseDate2,
				ServiceLifeYears:  8,
				RunningHours:      2100.25,
				Status:            "running",
			},
		}

		for i := range equipment {
			if err := tx.
				Where("equipment_code = ?", equipment[i].EquipmentCode).
				FirstOrCreate(&equipment[i]).Error; err != nil {
				return err
			}
		}

		// 5. 生产计划
		plans := []models.ProductionPlan{
			{
				PlanNo:          "PLAN-202611-001",
				LineID:          lines[0].ID,
				ProductName:     "电机底座",
				PlannedQuantity: 5000,
				ActualQuantity:  3200,
				PlanDate:        time.Date(2026, 11, 25, 0, 0, 0, 0, time.Local),
				Status:          "in_progress",
			},
			{
				PlanNo:          "PLAN-202611-002",
				LineID:          lines[1].ID,
				ProductName:     "动力传动组件",
				PlannedQuantity: 3000,
				ActualQuantity:  0,
				PlanDate:        time.Date(2026, 11, 28, 0, 0, 0, 0, time.Local),
				Status:          "planned",
			},
		}

		for i := range plans {
			if err := tx.
				Where("plan_no = ?", plans[i].PlanNo).
				FirstOrCreate(&plans[i]).Error; err != nil {
				return err
			}
		}

		// 6. 工单
		plan1ID := plans[0].ID
		plan2ID := plans[1].ID
		responsibleUserID := users[1].ID
		startedAt := time.Date(2026, 11, 25, 8, 0, 0, 0, time.Local)

		workOrders := []models.WorkOrder{
			{
				WorkOrderNo:       "WO-20261125-001",
				PlanID:            &plan1ID,
				LineID:            lines[0].ID,
				ProductName:       "电机底座",
				ProductBatchNo:    "BATCH-20261125-A",
				ResponsibleUserID: &responsibleUserID,
				PlannedQuantity:   2500,
				CompletedQuantity: 2100,
				Status:            "in_progress",
				StartedAt:         &startedAt,
			},
			{
				WorkOrderNo:       "WO-20261125-002",
				PlanID:            &plan1ID,
				LineID:            lines[0].ID,
				ProductName:       "电机底座",
				ProductBatchNo:    "BATCH-20261125-B",
				ResponsibleUserID: &responsibleUserID,
				PlannedQuantity:   2500,
				CompletedQuantity: 1100,
				Status:            "in_progress",
				StartedAt:         &startedAt,
			},
			{
				WorkOrderNo:       "WO-20261128-001",
				PlanID:            &plan2ID,
				LineID:            lines[1].ID,
				ProductName:       "动力传动组件",
				ProductBatchNo:    "BATCH-20261128-A",
				ResponsibleUserID: &responsibleUserID,
				PlannedQuantity:   3000,
				CompletedQuantity: 0,
				Status:            "pending",
			},
		}

		for i := range workOrders {
			if err := tx.
				Where("work_order_no = ?", workOrders[i].WorkOrderNo).
				FirstOrCreate(&workOrders[i]).Error; err != nil {
				return err
			}
		}

		// 7. 质量检验
		inspectorID := users[1].ID
		inspections := []models.QualityInspection{
			{
				InspectionNo:        "QI-20261125-001",
				WorkOrderID:         workOrders[0].ID,
				ProductName:         "电机底座",
				BatchNo:             "BATCH-20261125-A",
				InspectionItems:     "外观、尺寸、硬度、焊接质量",
				InspectionStandard:  "GB/T 1804-m",
				InspectionEquipment: "三坐标测量仪",
				InspectorID:         &inspectorID,
				SampleQuantity:      50,
				PassedQuantity:      48,
				FailedQuantity:      2,
				DefectType:          "表面划伤",
				Disposition:         "返工",
				Result:              "passed",
				InspectionTime:      time.Date(2026, 11, 25, 16, 30, 0, 0, time.Local),
			},
			{
				InspectionNo:        "QI-20261126-001",
				WorkOrderID:         workOrders[1].ID,
				ProductName:         "电机底座",
				BatchNo:             "BATCH-20261125-B",
				InspectionItems:     "外观、关键尺寸、平面度",
				InspectionStandard:  "GB/T 1804-m",
				InspectionEquipment: "三坐标测量仪",
				InspectorID:         &inspectorID,
				SampleQuantity:      40,
				PassedQuantity:      40,
				FailedQuantity:      0,
				Disposition:         "放行",
				Result:              "passed",
				InspectionTime:      time.Date(2026, 11, 26, 15, 0, 0, 0, time.Local),
			},
		}

		for i := range inspections {
			if err := tx.
				Where("inspection_no = ?", inspections[i].InspectionNo).
				FirstOrCreate(&inspections[i]).Error; err != nil {
				return err
			}
		}

		// 8. 成本与能源记录
		recordDate := time.Date(2026, 11, 30, 0, 0, 0, 0, time.Local)
		costRecords := []models.CostEnergyRecord{
			{
				RecordDate: recordDate,
				LineID:     &line1ID,
				Category:   models.CostEnergyElectricity,
				Amount:     2350.8,
				Quantity:   3926.3,
				Reason:     "铸造线日常耗电",
			},
			{
				RecordDate: recordDate,
				LineID:     &line1ID,
				Category:   models.CostEnergyWater,
				Amount:     420.5,
				Quantity:   85.2,
				Reason:     "冷却水消耗",
			},
			{
				RecordDate: recordDate,
				LineID:     &line1ID,
				Category:   models.CostEnergyDowntime,
				Amount:     780,
				Minutes:    45,
				Reason:     "液压机设备维护",
			},
			{
				RecordDate: recordDate,
				LineID:     &line2ID,
				Category:   models.CostEnergyElectricity,
				Amount:     1680.25,
				Quantity:   2800.4,
				Reason:     "装配线日常耗电",
			},
			{
				RecordDate: recordDate,
				LineID:     &line2ID,
				Category:   models.CostEnergyLabor,
				Amount:     3200,
				Quantity:   8,
				Reason:     "当班人工成本",
			},
		}

		for i := range costRecords {
			if err := tx.
				Where(
					"record_date = ? AND line_id = ? AND category = ?",
					costRecords[i].RecordDate,
					costRecords[i].LineID,
					costRecords[i].Category,
				).
				FirstOrCreate(&costRecords[i]).Error; err != nil {
				return err
			}
		}

		// 9. 设备监控记录
		monitorRecords := []models.EquipmentMonitorRecord{
			{
				EquipmentID:   equipment[0].ID,
				RecordType:    models.MonitorRecordTelemetry,
				RecordedAt:    time.Date(2026, 11, 30, 9, 0, 0, 0, time.Local),
				Temperature:   68.5,
				Pressure:      18.6,
				MotorSpeed:    1480,
				Current:       42.3,
				Voltage:       380,
				Power:         14.8,
				LoadPercent:   76.5,
				FlowRate:      12.4,
				ProcessStatus: "normal",
			},
			{
				EquipmentID:   equipment[0].ID,
				RecordType:    models.MonitorRecordAlarm,
				RecordedAt:    time.Date(2026, 11, 30, 9, 15, 0, 0, time.Local),
				Temperature:   82.4,
				Pressure:      20.2,
				LoadPercent:   94,
				Title:         "液压机温度偏高",
				Description:   "设备温度超过预警阈值，请检查冷却系统",
				Level:         "warning",
				HandlerID:     &responsibleUserID,
				ProcessStatus: "processing",
			},
			{
				EquipmentID:   equipment[1].ID,
				RecordType:    models.MonitorRecordTelemetry,
				RecordedAt:    time.Date(2026, 11, 30, 10, 0, 0, 0, time.Local),
				Temperature:   45.2,
				Pressure:      6.4,
				MotorSpeed:    1200,
				Current:       18.5,
				Voltage:       380,
				Power:         6.2,
				LoadPercent:   62.8,
				ProcessStatus: "normal",
			},
		}

		for i := range monitorRecords {
			if err := tx.
				Where(
					"equipment_id = ? AND record_type = ? AND recorded_at = ?",
					monitorRecords[i].EquipmentID,
					monitorRecords[i].RecordType,
					monitorRecords[i].RecordedAt,
				).
				FirstOrCreate(&monitorRecords[i]).Error; err != nil {
				return err
			}
		}

		return nil
	})
}
