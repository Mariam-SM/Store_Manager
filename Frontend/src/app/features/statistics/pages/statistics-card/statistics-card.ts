import { Component, input } from '@angular/core';
import { NgClass, DecimalPipe } from '@angular/common';

@Component({
  selector: 'app-statistics-card',
  imports: [NgClass, DecimalPipe],
  templateUrl: './statistics-card.html',
  styleUrl: './statistics-card.scss',
})
export class StatisticsCardComponent {
  label  = input.required<string>();
  value  = input.required<number>();
  accent = input<'default' | 'green' | 'amber' | 'red' | 'blue'>('default');
}