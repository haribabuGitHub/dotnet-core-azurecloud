import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { QueryDesignerWizardComponent } from './querydesignerwizard.component';

describe('QueryDesignerWizardComponent', () => {
  let component: QueryDesignerWizardComponent;
  let fixture: ComponentFixture<QueryDesignerWizardComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [QueryDesignerWizardComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(QueryDesignerWizardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
