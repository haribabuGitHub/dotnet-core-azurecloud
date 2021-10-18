import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransreservemappingComponent } from './transreservemapping.component';

describe('TransreservemappingComponent', () => {
  let component: TransreservemappingComponent;
  let fixture: ComponentFixture<TransreservemappingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ TransreservemappingComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(TransreservemappingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
