import { Component, OnInit, ViewChild } from '@angular/core';
import { DxDataGridComponent } from 'devextreme-angular';
import { GridService, GridItem } from '../../services/grid.service';
import { exportDataGrid } from 'devextreme/excel_exporter';
import { Workbook } from 'exceljs';
import { saveAs } from 'file-saver';

@Component({
  selector: 'app-grid',
  templateUrl: './grid.component.html',
  styleUrls: ['./grid.component.scss']
})
export class GridComponent implements OnInit {
  @ViewChild(DxDataGridComponent, { static: false }) dataGrid!: DxDataGridComponent;

  dataSource: any;
  loading = false;
  error = '';

  // Grid configuration
  allowColumnReordering = true;
  allowColumnResizing = true;
  columnAutoWidth = true;
  showBorders = true;
  showRowLines = true;
  showColumnLines = true;
  rowAlternationEnabled = true;
  hoverStateEnabled = true;

  // Paging configuration
  pagingEnabled = true;
  pageSize = 10;
  pageSizes = [10, 25, 50, 100];

  // Filtering configuration
  filterRowVisible = true;
  headerFilterVisible = true;

  // Grouping configuration
  groupingAutoExpandAll = false;

  // Selection configuration
  selectionMode = 'multiple';
  showCheckBoxesMode = 'always';

  // Export configuration
  exportEnabled = true;

  constructor(private gridService: GridService) {}

  ngOnInit(): void {
    this.setupDataSource();
  }

  setupDataSource(): void {
    this.dataSource = {
      load: async (loadOptions: any) => {
        this.loading = true;
        this.error = '';

        const skip = loadOptions.skip || 0;
        const take = loadOptions.take || this.pageSize;
        const search = loadOptions.searchValue || '';

        let sortField = '';
        let sortOrder = 'asc';
        if (loadOptions.sort?.length) {
          sortField = loadOptions.sort[0].selector;
          sortOrder = loadOptions.sort[0].desc ? 'desc' : 'asc';
        }

        try {
          const response = await this.gridService.getGridItems(skip, take, search, sortField, sortOrder).toPromise();
          this.loading = false;

          if (response?.success && response.data) {
            return {
              data: response.data.data,
              totalCount: response.data.totalCount
            };
          } else {
            this.error = response?.message || 'Failed to load data';
            return { data: [], totalCount: 0 };
          }
        } catch (err: any) {
          this.loading = false;
          this.error = err.message || 'Failed to load data';
          return { data: [], totalCount: 0 };
        }
      }
    };
  }

  onExporting(e: any): void {
    const workbook = new Workbook();
    const worksheet = workbook.addWorksheet('Grid Data');

    exportDataGrid({
      component: e.component,
      worksheet,
      autoFilterEnabled: true
    }).then(() => {
      workbook.xlsx.writeBuffer().then((buffer: ArrayBuffer) => {
        saveAs(new Blob([buffer], { type: 'application/octet-stream' }), 'GridData.xlsx');
      });
    });

    e.cancel = true;
  }

  onRowInserted(e: any): void {
    console.log('Row inserted:', e.data);
  }

  onRowUpdated(e: any): void {
    console.log('Row updated:', e.data);
  }

  onRowRemoved(e: any): void {
    console.log('Row removed:', e.data);
  }

  refreshGrid(): void {
    this.dataGrid?.instance.refresh();
  }

  clearFilter(): void {
    this.dataGrid?.instance.clearFilter();
  }

  expandAllGroups(): void {
    this.dataGrid?.instance.expandAll(-1);
  }

  collapseAllGroups(): void {
    this.dataGrid?.instance.collapseAll(-1);
  }

  getSelectedRowsData(): GridItem[] {
    return this.dataGrid?.instance.getSelectedRowsData() || [];
  }

  formatRand(value: number): string {
  return 'R' + new Intl.NumberFormat('en-ZA', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  }).format(value);
}

  formatDate(cellInfo: any): string {
    return new Date(cellInfo.value).toLocaleDateString();
  }

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active':
        return 'status-active';
      case 'inactive':
        return 'status-inactive';
      case 'pending':
        return 'status-pending';
      default:
        return 'status-default';
    }
  }
}
