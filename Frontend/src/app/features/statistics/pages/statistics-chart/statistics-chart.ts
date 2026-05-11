import { Component, input, AfterViewInit, OnChanges, ElementRef, viewChild } from '@angular/core';
import {
  Chart,
  ArcElement, DoughnutController,
  BarElement, BarController,
  CategoryScale, LinearScale,
  Tooltip, Legend
} from 'chart.js';

Chart.register(ArcElement, DoughnutController, BarElement, BarController, CategoryScale, LinearScale, Tooltip, Legend);

@Component({
  selector: 'app-statistics-chart',
  imports: [],
  templateUrl: './statistics-chart.html',
  styleUrl: './statistics-chart.scss',
})
export class StatisticsChartComponent implements AfterViewInit, OnChanges {

  // Products inputs (optional)
  available    = input<number>();
  outOfStock   = input<number>();
  discontinued = input<number>();

  // Users inputs (optional)
  totalUsers = input<number>();
  active     = input<number>();
  inactive   = input<number>();

  canvasRef = viewChild.required<ElementRef<HTMLCanvasElement>>('chartCanvas');

  private chart: Chart | null = null;

  get isProductsChart(): boolean {
    return this.available() !== undefined;
  }

  ngAfterViewInit(): void {
    if (this.isProductsChart) {
      this.initDonut();
    } else {
      this.initBar();
    }
  }

  ngOnChanges(): void {
    if (!this.chart) return;

    if (this.isProductsChart) {
      this.chart.data.datasets[0].data = [
        this.available() ?? 0,
        this.outOfStock() ?? 0,
        this.discontinued() ?? 0,
      ];
    } else {
      this.chart.data.datasets[0].data = [
        this.totalUsers() ?? 0,
        this.active() ?? 0,
        this.inactive() ?? 0,
      ];
    }

    this.chart.update();
  }

  private initDonut(): void {
    const ctx = this.canvasRef().nativeElement.getContext('2d');
    if (!ctx) return;

    this.chart = new Chart(ctx, {
      type: 'doughnut',
      data: {
        labels: ['Available', 'Out of Stock', 'Discontinued'],
        datasets: [{
          data: [this.available() ?? 0, this.outOfStock() ?? 0, this.discontinued() ?? 0],
          backgroundColor: ['#15803d', '#b45309', '#b91c1c'],
          borderColor    : ['#1e293b', '#1e293b', '#1e293b'],
          borderWidth: 3,
          hoverOffset: 6,
        }]
      },
      options: {
        responsive: true,
        cutout    : '72%',
        plugins: {
          legend: {
            position: 'bottom',
            labels: {
              padding        : 20,
              font           : { size: 12 },
              color          : '#94a3b8',
              usePointStyle  : true,
              pointStyleWidth: 10,
            }
          },
          tooltip: {
            callbacks: {
              label: (ctx) => ` ${ctx.label}: ${ctx.parsed}`
            }
          }
        }
      }
    });
  }

  private initBar(): void {
    const ctx = this.canvasRef().nativeElement.getContext('2d');
    if (!ctx) return;

    this.chart = new Chart(ctx, {
      type: 'bar',
      data: {
        labels: ['Total', 'Active', 'Inactive'],
        datasets: [{
          label: 'Users',
          data : [this.totalUsers() ?? 0, this.active() ?? 0, this.inactive() ?? 0],
          backgroundColor: ['#6366f1', '#15803d', '#b91c1c'],
          borderColor    : ['#6366f1', '#15803d', '#b91c1c'],
          borderWidth  : 0,
          borderRadius : 8,
          barThickness : 40,
        }]
      },
      options: {
        responsive: true,
        plugins: {
          legend: { display: false },
          tooltip: {
            callbacks: {
              label: (ctx) => ` ${ctx.label}: ${ctx.parsed.y}`
            }
          }
        },
        scales: {
          x: {
            grid  : { display: false },
            ticks : { color: '#94a3b8', font: { size: 13 } },
            border: { display: false }
          },
          y: {
            grid  : { color: '#1e293b' },
            ticks : { color: '#94a3b8', font: { size: 12 }, stepSize: 1 },
            border: { display: false }
          }
        }
      }
    });
  }
}