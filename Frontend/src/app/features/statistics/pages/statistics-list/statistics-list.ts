import { Component, inject, OnInit, signal } from '@angular/core';
import { StatisticsService } from '../../core/services/statistics-service';
import { StatisticsResponse } from '../../core/models/statistics-response';
import { AlertService } from '../../../../core/services/alert-service';
import { StatisticsCardComponent } from "../statistics-card/statistics-card";
import { StatisticsChartComponent } from '../statistics-chart/statistics-chart';


@Component({
  selector: 'app-statistics-list',
  imports: [StatisticsCardComponent, StatisticsChartComponent],
  templateUrl: './statistics-list.html',
  styleUrl: './statistics-list.scss',
})
export class StatisticsList implements OnInit {

  private statisticsService = inject(StatisticsService);
  private alertService      = inject(AlertService);

  statistics = signal<StatisticsResponse | null>(null);
  loading    = signal(false);

  ngOnInit(): void {
    this.loadStatistics();
  }

  loadStatistics(): void {
    this.loading.set(true);

    this.statisticsService.getStatistics().subscribe({
      next: (response) => {
        this.statistics.set(response);
        this.loading.set(false);
      },
      error: () => {
        this.alertService.showError('Failed to load statistics. Please try again later.');
        this.loading.set(false);
      }
    });
  }
}