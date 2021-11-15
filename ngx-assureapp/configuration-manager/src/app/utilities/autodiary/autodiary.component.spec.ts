import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { AutoDiaryComponent } from './autodiary.component';

describe('AutoDiaryComponent', () => {
  let component: AutoDiaryComponent;
  let fixture: ComponentFixture<AutoDiaryComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [AutoDiaryComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AutoDiaryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
