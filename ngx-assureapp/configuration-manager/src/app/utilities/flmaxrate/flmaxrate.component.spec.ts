import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FlmaxrateComponent } from './flmaxrate.component';

describe('FlmaxrateComponent', () => {
  let component: FlmaxrateComponent;
  let fixture: ComponentFixture<FlmaxrateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ FlmaxrateComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FlmaxrateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
